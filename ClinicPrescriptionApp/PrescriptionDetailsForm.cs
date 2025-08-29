using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class PrescriptionDetailsForm : Form
    {
        private int prescriptionId;
        private ListView listView;

        public PrescriptionDetailsForm(int prescriptionId)
        {
            this.prescriptionId = prescriptionId;
            InitializeUI();
            LoadPrescriptionDetails();
        }

        private void InitializeUI()
        {
            this.Text = "Prescription Details";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label header = new Label()
            {
                Text = "🧾 Prescription Medicines",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkSlateBlue
            };

            listView = new ListView()
            {
                View = View.Details,
                Dock = DockStyle.Fill,
                FullRowSelect = true,
                Font = new Font("Segoe UI", 12),
                GridLines = true
            };

            listView.Columns.Add("Medicine", 200);
            listView.Columns.Add("Dosage", 150);
            listView.Columns.Add("Duration", 150);

            this.Controls.Add(listView);
            this.Controls.Add(header);
        }

        private void LoadPrescriptionDetails()
        {
            string path = System.IO.Path.Combine(Application.StartupPath, "clinic.db");
            using (var conn = new SQLiteConnection($"Data Source={path};"))
            {
                conn.Open();
                string query = @"
                    SELECT m.Name, d.Dosage, d.Duration
                    FROM PrescriptionDetails d
                    JOIN Medicines m ON d.MedicineID = m.MedicineID
                    WHERE d.PrescriptionID = @id";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", prescriptionId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ListViewItem(reader["Name"].ToString());
                            item.SubItems.Add(reader["Dosage"].ToString());
                            item.SubItems.Add(reader["Duration"].ToString());
                            listView.Items.Add(item);
                        }

                        if (listView.Items.Count == 0)
                        {
                            MessageBox.Show("No medicine details found for this prescription.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                }
            }
        }
    }
}
