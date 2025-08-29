// WritePrescriptionForm.cs
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClinicApp
{
    public partial class WritePrescriptionForm : Form
    {
        private ComboBox cmbPatient;
        private TextBox txtNotes;
        private DataGridView dgvMedicines;
        private Button btnAddRow, btnSave, btnPrint;
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
        private List<string> allMedicines;

        // دوال Windows API لتعديل الـ Padding داخل TextBox
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int EM_SETMARGINS = 0x00D3;
        private const int EC_LEFTMARGIN = 0x1;
        private const int EC_RIGHTMARGIN = 0x2;

        public WritePrescriptionForm()
        {
            this.Text = "Write Prescription";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            InitializeUI();

            LoadPatients();
            LoadMedicineList();
        }

        private void InitializeUI()
        {
            Label lblHeader = new Label()
            {
                Text = "\uD83D\uDC8A Write New Prescription",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkSlateBlue
            };
            this.Controls.Add(lblHeader);

            Label lblPatient = new Label() { Text = "Patient:", Location = new Point(40, 80), Font = new Font("Segoe UI", 12) };
            cmbPatient = new ComboBox()
            {
                Location = new Point(140, 75),
                Width = 400,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Margin = new Padding(3)
            };

            Label lblNotes = new Label() { Text = "Notes:", Location = new Point(40, 130), Font = new Font("Segoe UI", 12) };
            txtNotes = new TextBox()
            {
                Location = new Point(140, 125),
                Width = 600,
                Height = 80, 
                Multiline = true,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(3)
            };

            // Apply internal padding to txtNotes on form Load
            this.Load += (s, e) =>
            {
                // left = 10 px, right = 10 px
                int left = 10;
                int right = 10;
                IntPtr wParam = (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN);
                IntPtr lParam = (IntPtr)((right << 16) | (left & 0xFFFF));
                SendMessage(txtNotes.Handle, EM_SETMARGINS, wParam, lParam);
            };

            // DataGridView
            dgvMedicines = new DataGridView()
            {
                Location = new Point(40, 210),
                Size = new Size(this.ClientSize.Width - 80, this.ClientSize.Height - 330),
                AllowUserToAddRows = false,
                ColumnCount = 2,
                Font = new Font("Segoe UI", 11),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.WhiteSmoke,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            dgvMedicines.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle()
            {
                BackColor = Color.LightSteelBlue,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            dgvMedicines.Columns[0].Name = "Medicine";
            dgvMedicines.Columns[1].Name = "Dosage";
            dgvMedicines.EditingControlShowing += DgvMedicines_EditingControlShowing;

            btnAddRow = new Button() { Text = "+ Add Medicine", Location = new Point(40, this.ClientSize.Height - 100), Width = 180, Height = 40, Font = new Font("Segoe UI", 10), BackColor = Color.LightSteelBlue };
            btnAddRow.Click += (s, e) => dgvMedicines.Rows.Add();

            btnSave = new Button() { Text = "Save Prescription", Location = new Point(240, this.ClientSize.Height - 100), Width = 200, Height = 40, Font = new Font("Segoe UI", 10), BackColor = Color.LightSteelBlue };
            btnSave.Click += BtnSave_Click;

            btnPrint = new Button() { Text = "Print Prescription", Location = new Point(470, this.ClientSize.Height - 100), Width = 200, Height = 40, Font = new Font("Segoe UI", 10), BackColor = Color.LightSteelBlue };
            btnPrint.Click += BtnPrint_Click;

            this.Controls.Add(lblPatient);
            this.Controls.Add(cmbPatient);
            this.Controls.Add(lblNotes);
            this.Controls.Add(txtNotes);
            this.Controls.Add(dgvMedicines);
            this.Controls.Add(btnAddRow);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnPrint);

            this.Resize += (s, e) =>
            {
                dgvMedicines.Size = new Size(this.ClientSize.Width - 80, this.ClientSize.Height - 330);
                btnAddRow.Location = new Point(40, this.ClientSize.Height - 100);
                btnSave.Location = new Point(240, this.ClientSize.Height - 100);
                btnPrint.Location = new Point(470, this.ClientSize.Height - 100);
            };
        }

        private void DgvMedicines_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
           
            if (e.Control is TextBox tb)
            {
                int colIndex = dgvMedicines.CurrentCell?.ColumnIndex ?? -1;

                if (colIndex == 0) // Medicine column
                {
                    tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    tb.AutoCompleteSource = AutoCompleteSource.CustomSource;

                    var source = new AutoCompleteStringCollection();
                    if (allMedicines != null && allMedicines.Count > 0)
                        source.AddRange(allMedicines.ToArray());
                    tb.AutoCompleteCustomSource = source;
                }
                else if (colIndex == 1) // Dosage column
                {
                    tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    tb.AutoCompleteSource = AutoCompleteSource.CustomSource;

                    var dosageSuggestions = new AutoCompleteStringCollection();
                    dosageSuggestions.AddRange(new string[]
                    {
                        "قرص بعد الفطار",
                        "قرص قبل الفطار",
                        "قرص بعد الغدا",
                        "قرص قبل الغدا",
                        "قرص بعد العشا",
                        "قرص قبل العشا",
                        "قرص قبل النوم",
                        "قرص كل 8 ساعات",
                        "قرص كل 12 ساعة",
                        "قرص عند اللزوم",
                        "نص قرص قبل الفطار",
                        "نص قرص بعد الفطار",
                        "نص قرص قبل الغدا",
                        "نص قرص بعد الغدا",
                        "نص قرص قبل العشا",
                        "نص قرص بعد العشا",
                        "ملعقة صغيرة قبل الفطار",
                        "ملعقة صغيرة بعد الفطار",
                        "ملعقة صغيرة قبل الغدا",
                        "ملعقة صغيرة بعد الغدا",
                        "ملعقة صغيرة قبل العشا",
                        "ملعقة صغيرة بعد العشا",
                        "ملعقة كبيرة قبل الفطار",
                        "ملعقة كبيرة بعد الفطار",
                        "ملعقة كبيرة قبل الغدا",
                        "ملعقة كبيرة بعد الغدا",
                        "ملعقة كبيرة قبل العشا",
                        "ملعقة كبيرة بعد العشا",
                        "كيس قبل الفطار",
                        "كيس بعد الفطار",
                        "كيس قبل الغدا",
                        "كيس بعد الغدا",
                        "كيس قبل العشا",
                        "كيس بعد العشا",
                        "قرص يومياً",
                        "قرص كل 6 ساعات",
                        "قرص كل 8 ساعات",
                        "قرص كل 12 ساعة",
                        "قرص كل 24 ساعة",
                        "قرص مرتين يومياً",
                        "قرص 3 مرات يومياً",
                        "حقنة عضل يومياً",
                        "حقنة عضل كل 12 ساعة",
                        "حقنة عضل كل 24 ساعة",
                        "حقنة وريد ببطء",
                        "حقنة كل أسبوع",
                        "أمبول عند اللزوم",
                        "10 نقط صباحاً",
                        "10 نقط مساءً",
                        "5 نقط كل 8 ساعات",
                        "نقط عند اللزوم",
                        "لبوسة صباحاً",
                        "لبوسة مساءً",
                        "لبوسة كل 12 ساعة",
                        "لبوسة عند اللزوم",
                        "دهان مرتين يومياً",
                        "دهان 3 مرات يومياً",
                        "دهان عند اللزوم",
                        "بختين صباحاً",
                        "بختين مساءً",
                        "بخة كل 12 ساعة",
                        "بختين عند اللزوم",
                        "نصف قرص صباحاً",
                        "نصف قرص مساءً",
                        "ربع قرص يومياً",
                        "2 قرص بعد الأكل",
                        "2 قرص قبل النوم",
                        "قرص قبل الاكل",
                        "قرص بعد الاكل",
                        "نصف قرص قبل الاكل",
                        "نصف قرص بعد الاكل",
                        "قبل الاكل بنصف ساعة",
                        "ثلاث مرات يوميا",
                        "مرتان يوميا",
                        "بعد الاكل",
                        "قبل الاكل"
                    });

                    tb.AutoCompleteCustomSource = dosageSuggestions;
                }
                else
                {
                    tb.AutoCompleteMode = AutoCompleteMode.None;
                }
            }
        }

        private void LoadMedicineList()
        {
            allMedicines = new List<string>();
            try
            {
                string dbPath = Path.Combine(Application.StartupPath, "clinic.db");
                if (!File.Exists(dbPath)) return;

                using (var conn = new SQLiteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string query = "SELECT Name FROM Medicines";
                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allMedicines.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch
            {
                
            }
        }

        private void LoadPatients()
        {
            try
            {
                string dbPath = Path.Combine(Application.StartupPath, "clinic.db");
                if (!File.Exists(dbPath)) return;

                using (var conn = new SQLiteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string query = "SELECT PatientID, Name FROM Patients";
                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbPatient.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["PatientID"])));
                        }
                    }
                }
            }
            catch
            {
                
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            ComboBoxItem selectedPatient = cmbPatient.SelectedItem as ComboBoxItem;
            if (selectedPatient == null)
            {
                MessageBox.Show("Please select a patient.");
                return;
            }

            try
            {
                string dbPath = Path.Combine(Application.StartupPath, "clinic.db");
                using (var conn = new SQLiteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string insertPrescription = @"INSERT INTO Prescriptions (PatientID, Date, Notes) VALUES (@pid, @date, @notes); SELECT last_insert_rowid();";
                    long prescriptionId;

                    using (var cmd = new SQLiteCommand(insertPrescription, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", selectedPatient.Value);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@notes", txtNotes.Text);
                        prescriptionId = Convert.ToInt64(cmd.ExecuteScalar());
                    }

                    foreach (DataGridViewRow row in dgvMedicines.Rows)
                    {
                        if (row.Cells[0].Value == null) continue;
                        string medName = row.Cells[0].Value.ToString();
                        string dosage = row.Cells[1].Value?.ToString() ?? "";

                        int medId = GetOrCreateMedicineId(conn, medName);

                        using (var cmd = new SQLiteCommand("INSERT INTO PrescriptionDetails (PrescriptionID, MedicineID, Dosage) VALUES (@pid, @mid, @dosage);", conn))
                        {
                            cmd.Parameters.AddWithValue("@pid", prescriptionId);
                            cmd.Parameters.AddWithValue("@mid", medId);
                            cmd.Parameters.AddWithValue("@dosage", dosage);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (sender != null)
                        MessageBox.Show("Prescription saved successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving prescription: " + ex.Message);
            }
        }

        private int GetOrCreateMedicineId(SQLiteConnection conn, string medicineName)
        {
            using (var check = new SQLiteCommand("SELECT MedicineID FROM Medicines WHERE Name = @name", conn))
            {
                check.Parameters.AddWithValue("@name", medicineName);
                var result = check.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    return Convert.ToInt32(result);
            }

            using (var insert = new SQLiteCommand("INSERT INTO Medicines (Name) VALUES (@name); SELECT last_insert_rowid();", conn))
            {
                insert.Parameters.AddWithValue("@name", medicineName);
                return Convert.ToInt32(insert.ExecuteScalar());
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // حفظ قبل الطباعة
            BtnSave_Click(null, null);

            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintPage;
            printPreviewDialog = new PrintPreviewDialog { Document = printDocument };
            try
            {
                printPreviewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error showing print preview: " + ex.Message);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // الخلفية
            string imagePath = Path.Combine(Application.StartupPath, "Resources", "clinic.jpg");
            using (Image bg = Image.FromFile(imagePath))
            {
                g.DrawImage(bg, new Rectangle(0, 0, e.PageBounds.Width, e.PageBounds.Height));
            }

            using (Font fontHeader = new Font("Segoe UI", 17, FontStyle.Bold))
            using (Font fontNormalBold = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Font fontMed = new Font("Segoe UI", 15, FontStyle.Bold | FontStyle.Italic))
            {
                Brush brush = Brushes.Black;

                string patientName = "", patientAge = "",
                       prescriptionDate = DateTime.Now.ToString("yyyy-MM-dd"),
                       notes = txtNotes.Text;

                var selected = cmbPatient.SelectedItem as ComboBoxItem;
                if (selected == null) return;

                // قراءة بيانات المريض
                string path = Path.Combine(Application.StartupPath, "clinic.db");
                using (var conn = new SQLiteConnection($"Data Source={path};"))
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("SELECT Name, Age FROM Patients WHERE PatientID = @pid", conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", selected.Value);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                patientName = reader["Name"]?.ToString() ?? "";
                                patientAge = reader["Age"]?.ToString() ?? "";
                            }
                        }
                    }
                }

                // =======================
            
                // =======================
                float W = e.PageBounds.Width;
                float H = e.PageBounds.Height;

           
                const float PANEL_LEFT = 0.055f, PANEL_TOP = 0.055f;
                const float PANEL_WIDTH = 0.28f, PANEL_HEIGHT = 0.14f;

                RectangleF infoPanel = new RectangleF(
                    W * PANEL_LEFT,
                    H * PANEL_TOP,
                    W * PANEL_WIDTH,
                    H * PANEL_HEIGHT
                );

                float yNameRel = 0.08f;
                float yAgeRel = 0.33f;
                float yDateRel = 0.58f;

           
                float leftPadRel = 0.01f; 
                float widthRel = 0.62f; 
                float lineHRel = 0.18f; 

                RectangleF MakeLineRect(float yRel)
                {
                    float h = infoPanel.Height * lineHRel;
                    return new RectangleF(
                        infoPanel.Left + infoPanel.Width * leftPadRel,
                        infoPanel.Top + infoPanel.Height * yRel - h / 2f,
                        infoPanel.Width * widthRel,
                        h
                    );
                }

                RectangleF nameRect = MakeLineRect(yNameRel);
                RectangleF ageRect = MakeLineRect(yAgeRel);
                RectangleF dateRect = MakeLineRect(yDateRel);

                using (var fmt = new StringFormat(StringFormatFlags.DirectionRightToLeft))
                {
                    fmt.Alignment = StringAlignment.Near;
                    fmt.LineAlignment = StringAlignment.Center;

                    g.DrawString(patientName, fontNormalBold, brush, nameRect, fmt);
                    g.DrawString(patientAge, fontNormalBold, brush, ageRect, fmt);

                    using (var fmtDate = new StringFormat())
                    {
                        fmtDate.Alignment = StringAlignment.Near;
                        fmtDate.LineAlignment = StringAlignment.Center;
                        g.DrawString(prescriptionDate, fontNormalBold, brush, dateRect, fmtDate);
                    }
                }

                
               
                float bodyLeft = W * 0.18f;
                float bodyTop = H * 0.30f;
                float lineHeight = fontMed.GetHeight(g) + 10;

                g.DrawString("Medicinal Prescription:", fontHeader, brush, new PointF(bodyLeft, bodyTop));
                float y = bodyTop + lineHeight;

              
                float col1X = bodyLeft;          
                float col2X = bodyLeft + 250;    
              

                foreach (DataGridViewRow row in dgvMedicines.Rows)
                {
                    if (row.Cells[0].Value == null) continue;

                    string med = row.Cells[0].Value?.ToString() ?? "";
                    string dose = row.Cells[1].Value?.ToString() ?? "";
                   // string dur = row.Cells[2].Value?.ToString() ?? "";

                    g.DrawString("• " + med, fontMed, brush, new PointF(col1X, y));
                    g.DrawString("الجرعة: " + dose, fontMed, brush, new PointF(col2X, y));
                    //g.DrawString("المدة: " + dur, fontMed, brush, new PointF(col3X, y));

                    y += lineHeight;
                }

               
                if (!string.IsNullOrWhiteSpace(notes))
                {
                    y += 10;
                    g.DrawString("Notes:", fontHeader, brush, new PointF(bodyLeft, y));
                    y += lineHeight;

                    float notesWidth = W * 0.62f;
                    float notesHeight = H * 0.16f;
                    g.DrawString(notes, fontNormalBold, brush, new RectangleF(bodyLeft, y, notesWidth, notesHeight));
                }
            }
        }

        private class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public ComboBoxItem(string text, int value)
            {
                Text = text; Value = value;
            }
            public override string ToString() => Text;
        }
    }
}
