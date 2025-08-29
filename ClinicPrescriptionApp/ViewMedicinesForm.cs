using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class ViewMedicinesForm : Form
    {
        private DataGridView dgvMedicines;

        public ViewMedicinesForm()
        {
            this.Text = "All Medicines";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            InitializeUI();
            LoadMedicines();
        }

        private void InitializeUI()
        {
            Label lblHeader = new Label()
            {
                Text = "📋 All Medicines in System",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.MediumSlateBlue
            };
            this.Controls.Add(lblHeader);

            dgvMedicines = new DataGridView()
            {
                Location = new Point(30, 80),
                Size = new Size(720, 450),
                Font = new Font("Segoe UI", 11),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvMedicines.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle()
            {
                BackColor = Color.LightBlue,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            dgvMedicines.EnableHeadersVisualStyles = false;

            this.Controls.Add(dgvMedicines);
        }

        private void LoadMedicines()
        {
            string path = Path.Combine(Application.StartupPath, "clinic.db");

            using (var conn = new SQLiteConnection($"Data Source={path};"))
            {
                conn.Open();
                string query = "SELECT MedicineID AS ID, Name AS Medicine FROM Medicines ORDER BY Name ASC";

                using (var adapter = new SQLiteDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
            }
        }
    }
}
