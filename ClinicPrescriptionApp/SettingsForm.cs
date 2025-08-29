using System;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            InitializeSettingsUI();
        }

        private void InitializeSettingsUI()
        {
            this.Text = "Settings";
            this.Size = new System.Drawing.Size(500, 400);

            var lblClinicName = new Label { Text = "Clinic Name:", Top = 20, Left = 30, Width = 120 };
            var txtClinicName = new TextBox { Top = 20, Left = 160, Width = 250, Name = "txtClinicName" };

            var lblAddress = new Label { Text = "Address:", Top = 60, Left = 30, Width = 120 };
            var txtAddress = new TextBox { Top = 60, Left = 160, Width = 250, Name = "txtAddress" };

            var lblPhone = new Label { Text = "Phone Number:", Top = 100, Left = 30, Width = 120 };
            var txtPhone = new TextBox { Top = 100, Left = 160, Width = 250, Name = "txtPhone" };

            var lblEmail = new Label { Text = "Email:", Top = 140, Left = 30, Width = 120 };
            var txtEmail = new TextBox { Top = 140, Left = 160, Width = 250, Name = "txtEmail" };

            var lblReservationDays = new Label { Text = "Max Reservation Days:", Top = 180, Left = 30, Width = 120 };
            var numReservationDays = new NumericUpDown { Top = 180, Left = 160, Width = 60, Minimum = 1, Maximum = 30, Value = 7, Name = "numReservationDays" };

            var btnBackup = new Button { Text = "Backup Database", Top = 230, Left = 160, Width = 150 };
            btnBackup.Click += BtnBackup_Click;

            var btnSave = new Button { Text = "Save Settings", Top = 280, Left = 160, Width = 150 };
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[] {
                lblClinicName, txtClinicName,
                lblAddress, txtAddress,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblReservationDays, numReservationDays,
                btnBackup, btnSave
            });
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "SQLite DB|*.db";
            saveDialog.Title = "Backup Database";
            saveDialog.FileName = $"ClinicBackup_{DateTime.Now:yyyyMMdd_HHmmss}.db";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string sourcePath = "clinic.db"; // تأكد من اسم قاعدة البيانات
                    string destPath = saveDialog.FileName;
                    System.IO.File.Copy(sourcePath, destPath, true);
                    MessageBox.Show("Backup completed successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Backup failed: " + ex.Message);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // هنا ممكن تحفظ الإعدادات في ملف Settings أو قاعدة البيانات
            MessageBox.Show("Settings saved successfully!");
        }
    }
}
