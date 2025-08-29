using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class ViewPrescriptionsForm : Form
    {
        private ComboBox cmbPatients;
        private DataGridView dgvPrescriptions;
        private List<DataGridViewRow> allRows = new List<DataGridViewRow>();
        private int _currentPrescriptionId;

        public ViewPrescriptionsForm()
        {
            this.Text = "View Prescriptions";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
            InitializeUI();
            LoadPatients();
            LoadAllPrescriptions();
        }

        private void InitializeUI()
        {
            Label lblHeader = new Label()
            {
                Text = "\ud83d\udccb View Prescriptions",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkSlateBlue
            };

            Label lblPatient = new Label()
            {
                Text = "Select Patient:",
                Location = new Point(40, 80),
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            };

            cmbPatients = new ComboBox()
            {
                Location = new Point(160, 75),
                Width = 400,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems
            };
            cmbPatients.SelectedIndexChanged += CmbPatients_SelectedIndexChanged;

            dgvPrescriptions = new DataGridView()
            {
                Location = new Point(40, 130),
                Size = new Size(this.ClientSize.Width - 80, this.ClientSize.Height - 180),
                Font = new Font("Segoe UI", 11),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGray, Font = new Font("Segoe UI", 11, FontStyle.Bold) },
                RowTemplate = { Height = 35 }
            };

            dgvPrescriptions.Columns.Add("PrescriptionID", "ID");
            dgvPrescriptions.Columns.Add("Date", "Date");
            dgvPrescriptions.Columns.Add("Notes", "Notes");

            dgvPrescriptions.Columns.Add(new DataGridViewButtonColumn()
            {
                Text = "\ud83d\udc41 View",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightBlue }
            });
            dgvPrescriptions.Columns.Add(new DataGridViewButtonColumn()
            {
                Text = "\ud83d\udcf8 Print",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGreen }
            });
            dgvPrescriptions.Columns.Add(new DataGridViewButtonColumn()
            {
                Text = "\ud83d\uddd1 Delete",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightCoral }
            });

            dgvPrescriptions.CellClick += DgvPrescriptions_CellClick;

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblPatient);
            this.Controls.Add(cmbPatients);
            this.Controls.Add(dgvPrescriptions);

            this.Resize += (s, e) =>
            {
                dgvPrescriptions.Size = new Size(this.ClientSize.Width - 80, this.ClientSize.Height - 180);
            };
        }

        private void LoadPatients()
        {
            string path = Path.Combine(Application.StartupPath, "clinic.db");
            using (var conn = new SQLiteConnection($"Data Source={path};"))
            {
                conn.Open();
                string query = "SELECT PatientID, Name FROM Patients";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbPatients.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["PatientID"])));
                    }
                }
            }
        }

        private void LoadAllPrescriptions()
        {
            dgvPrescriptions.Rows.Clear();
            allRows.Clear();

            string path = Path.Combine(Application.StartupPath, "clinic.db");
            using (var conn = new SQLiteConnection($"Data Source={path};"))
            {
                conn.Open();
                string query = "SELECT PrescriptionID, Date, Notes FROM Prescriptions";
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int index = dgvPrescriptions.Rows.Add(
                            reader["PrescriptionID"],
                            reader["Date"],
                            reader["Notes"]
                        );

                        var newRow = (DataGridViewRow)dgvPrescriptions.Rows[index].Clone();
                        for (int i = 0; i < 3; i++)
                            newRow.Cells[i].Value = dgvPrescriptions.Rows[index].Cells[i].Value;

                        allRows.Add(newRow);
                    }
                }
            }
        }

        private void CmbPatients_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvPrescriptions.Rows.Clear();

            if (!(cmbPatients.SelectedItem is ComboBoxItem selectedPatient))
                return;

            foreach (var row in allRows)
            {
                if (row.Cells[0].Value != null)
                {
                    int prescriptionId = Convert.ToInt32(row.Cells[0].Value);
                    string path = Path.Combine(Application.StartupPath, "clinic.db");
                    using (var conn = new SQLiteConnection($"Data Source={path};"))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("SELECT PatientID FROM Prescriptions WHERE PrescriptionID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", prescriptionId);
                        var pid = Convert.ToInt32(cmd.ExecuteScalar());
                        if (pid == selectedPatient.Value)
                        {
                            dgvPrescriptions.Rows.Add(row.Clone());
                            for (int i = 0; i < 3; i++)
                                dgvPrescriptions.Rows[dgvPrescriptions.Rows.Count - 1].Cells[i].Value = row.Cells[i].Value;
                        }
                    }
                }
            }
        }

        private void DgvPrescriptions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int prescriptionId = Convert.ToInt32(dgvPrescriptions.Rows[e.RowIndex].Cells["PrescriptionID"].Value);

            if (e.ColumnIndex == 3) // View
            {
                var detailsForm = new PrescriptionDetailsForm(prescriptionId);
                detailsForm.ShowDialog();
            }
            else if (e.ColumnIndex == 4) // Print
            {
                PrintPrescription(prescriptionId);
            }
            else if (e.ColumnIndex == 5) // Delete
            {
                if (MessageBox.Show("Are you sure you want to delete this prescription?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DeletePrescription(prescriptionId);
                    dgvPrescriptions.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void DeletePrescription(int prescriptionId)
        {
            string path = Path.Combine(Application.StartupPath, "clinic.db");
            using (var conn = new SQLiteConnection($"Data Source={path};"))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    var cmd1 = new SQLiteCommand("DELETE FROM PrescriptionDetails WHERE PrescriptionID = @id", conn, trans);
                    cmd1.Parameters.AddWithValue("@id", prescriptionId);
                    cmd1.ExecuteNonQuery();

                    var cmd2 = new SQLiteCommand("DELETE FROM Prescriptions WHERE PrescriptionID = @id", conn, trans);
                    cmd2.Parameters.AddWithValue("@id", prescriptionId);
                    cmd2.ExecuteNonQuery();

                    trans.Commit();
                }

            }
        }

        private void PrintPrescription(int prescriptionId)
        {
            _currentPrescriptionId = prescriptionId;
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
            new PrintPreviewDialog { Document = printDoc, Width = 800, Height = 600 }.ShowDialog();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // ارسم الخلفية بالحجم الكامل للصفحة
            string imagePath = Path.Combine(Application.StartupPath, "Resources", "clinic.jpg");
            using (Image bg = Image.FromFile(imagePath))
            {
                g.DrawImage(bg, new Rectangle(0, 0, e.PageBounds.Width, e.PageBounds.Height));
            }

            // خطوط
            using (Font fontHeader = new Font("Segoe UI", 17, FontStyle.Bold))
            using (Font fontNormalBold = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Font fontMed = new Font("Segoe UI", 15, FontStyle.Bold | FontStyle.Italic))
            {
                Brush brush = Brushes.Black;

                string patientName = "", patientAge = "", prescriptionDate = "", notes = "";
                List<string> medicineLines = new List<string>();

                // --- قراءة البيانات من SQLite ---
                string path = Path.Combine(Application.StartupPath, "clinic.db");
                using (var conn = new SQLiteConnection($"Data Source={path};"))
                {
                    conn.Open();

                    using (var cmd = new SQLiteCommand(@"
                SELECT p.Name, p.Age, pr.Date, pr.Notes 
                FROM Prescriptions pr 
                JOIN Patients p ON pr.PatientID = p.PatientID 
                WHERE pr.PrescriptionID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _currentPrescriptionId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                patientName = reader["Name"]?.ToString() ?? "";
                                patientAge = reader["Age"]?.ToString() ?? "";
                                prescriptionDate = reader["Date"]?.ToString() ?? "";
                                notes = reader["Notes"]?.ToString() ?? "";
                            }
                        }
                    }

                    using (var cmd = new SQLiteCommand(@"
                SELECT m.Name, d.Dosage, d.Duration 
                FROM PrescriptionDetails d 
                JOIN Medicines m ON d.MedicineID = m.MedicineID 
                WHERE d.PrescriptionID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _currentPrescriptionId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string medLine = $"\u2022 {reader["Name"],-20}   الجرعة: {reader["Dosage"],-5}";

                                medicineLines.Add(medLine);
                            }
                        }
                    }
                }

                // =======================
                // 1) أماكن الاسم/السن/التاريخ (كنِسَب من الصفحة)
                // =======================
                float W = e.PageBounds.Width;
                float H = e.PageBounds.Height;

                // تقريب لأبعاد بانيل البيانات العلوية (الفقاعة الخضراء الشمال) كنسب من الصفحة.
                // لو محتاجة تزبيط بسيط: غيري القيم دي بس بمقدار صغير.
                const float PANEL_LEFT = 0.055f;  // 5.5% من عرض الصفحة
                const float PANEL_TOP = 0.055f;  // 5.5% من ارتفاع الصفحة
                const float PANEL_WIDTH = 0.28f;   // 28% من عرض الصفحة
                const float PANEL_HEIGHT = 0.14f;   // 14% من ارتفاع الصفحة

                RectangleF infoPanel = new RectangleF(
                    W * PANEL_LEFT,
                    H * PANEL_TOP,
                    W * PANEL_WIDTH,
                    H * PANEL_HEIGHT
                );

                // مواضع السطور الثلاثة داخل الـpanel (كنِسَب رأسية من ارتفاعها)
                // غيّريها 0.02 ↑↓ لو عايزة تزبّطي سنتميتر صغير.
                float yNameRel = 0.08f;
                float yAgeRel = 0.33f;
                float yDateRel = 0.58f;

                // مساحة الكتابة على السطور (داخل البانيل)
                float leftPadRel = 0.01f;  // مسافة داخلية من اليسار
                float widthRel = 0.62f;  // عرض منطقة الكتابة (تقريبًا طول النقط)
                float lineHRel = 0.18f;  // ارتفاع سطر الكتابة النسبي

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

                // محاذاة الكتابة داخل المستطيلات
                using (var fmt = new StringFormat(StringFormatFlags.DirectionRightToLeft))
                {
                    fmt.Alignment = StringAlignment.Near;      // تبدأ من جهة اليسار للمستطيل (على النقط)
                    fmt.LineAlignment = StringAlignment.Center;
                    fmt.Trimming = StringTrimming.EllipsisWord;
                    fmt.FormatFlags |= StringFormatFlags.NoClip;

                    g.DrawString(patientName, fontNormalBold, brush, nameRect, fmt);
                    g.DrawString(patientAge, fontNormalBold, brush, ageRect, fmt);

                    // التاريخ أرقام/علامات إنجليزي: نخليه بدون RTL عشان ما يعكسش
                    using (var fmtDate = new StringFormat())
                    {
                        fmtDate.Alignment = StringAlignment.Near;
                        fmtDate.LineAlignment = StringAlignment.Center;
                        g.DrawString(prescriptionDate, fontNormalBold, brush, dateRect, fmtDate);
                    }
                }

                // =======================
                // 2) العنوان وقائمة الأدوية
                // =======================
                // نقط بداية منطقة الوصفة كنِسَب برضه (علشان الليستة دايمًا تحت الـHeader)
                float bodyLeft = W * 0.18f;   // يمين شوية من الهامش
                float bodyTop = H * 0.30f;   // تحت البانيل
                float lineHeight = fontMed.GetHeight(g) + 10;

                g.DrawString("Medicinal Prescription:", fontHeader, brush, new PointF(bodyLeft, bodyTop));
                float y = bodyTop + lineHeight;

                foreach (var medLine in medicineLines)
                {
                    g.DrawString(medLine, fontMed, brush, new PointF(bodyLeft, y));
                    y += lineHeight;
                }

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    y += 10;
                    g.DrawString("Notes:", fontHeader, brush, new PointF(bodyLeft, y));
                    y += lineHeight;

                    // عرض مناسب للملاحظات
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
                Text = text;
                Value = value;
            }

            public override string ToString() => Text;
        }
    }
}
