using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicApp
{
    public partial class EditPatientForm : Form
    {
        private TextBox txtName;
        private NumericUpDown numAge;
        private TextBox txtPhone;
        private Button btnSave;
        private Button btnCancel;

        private int patientId;

        public EditPatientForm(int patientId, string currentName, int currentAge, string currentPhone)
        {
            this.patientId = patientId;
            this.Text = "Edit Patient";
            this.Size = new Size(470, 370);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label lblHeader = new Label()
            {
                Text = "✏️ Edit Patient Info",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkSlateBlue
            };

            Label lblName = new Label()
            {
                Text = "Name:",
                Location = new Point(40, 80),
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            };

            txtName = new TextBox()
            {
                Location = new Point(130, 75),
                Width = 270,
                Font = new Font("Segoe UI", 12),
                Text = currentName,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            Label lblAge = new Label()
            {
                Text = "Age:",
                Location = new Point(40, 130),
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            };

            numAge = new NumericUpDown()
            {
                Location = new Point(130, 125),
                Width = 100,
                Font = new Font("Segoe UI", 12),
                Minimum = 0,
                Maximum = 150,
                Value = currentAge,
                TextAlign = HorizontalAlignment.Left
            };

            Label lblPhone = new Label()
            {
                Text = "Phone:",
                Location = new Point(40, 180),
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            };

            txtPhone = new TextBox()
            {
                Location = new Point(130, 175),
                Width = 270,
                Font = new Font("Segoe UI", 12),
                Text = currentPhone,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            btnSave = new Button()
            {
                Text = "Save",
                Width = 120,
                Height = 40,
                Location = new Point(90, 240),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button()
            {
                Text = "Cancel",
                Width = 120,
                Height = 40,
                Location = new Point(240, 240),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(lblHeader);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblAge);
            this.Controls.Add(numAge);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string newName = txtName.Text.Trim();
            int newAge = (int)numAge.Value;
            string newPhone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Name cannot be empty.");
                return;
            }

            string connectionString = "Data Source=clinic.db;Version=3;";
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string updateQuery = "UPDATE Patients SET Name = @name, Age = @age, Phone = @phone WHERE PatientID = @id";

                using (var cmd = new SQLiteCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newName);
                    cmd.Parameters.AddWithValue("@age", newAge);
                    cmd.Parameters.AddWithValue("@phone", newPhone);
                    cmd.Parameters.AddWithValue("@id", patientId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Patient updated successfully.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
