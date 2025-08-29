using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class RegisterPatientForm : Form
    {
        private TextBox txtName;
        private NumericUpDown numAge;
        private ComboBox cmbGender;
        private TextBox txtPhone;
        private Button btnSave;

        public RegisterPatientForm()
        {
            this.Text = "Register New Patient";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label()
            {
                Text = "🧍 Register New Patient",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(100, 20),
                ForeColor = Color.Teal
            };
            this.Controls.Add(lblTitle);

            TableLayoutPanel layout = new TableLayoutPanel()
            {
                ColumnCount = 2,
                RowCount = 5,
                Dock = DockStyle.None,
                Size = new Size(300, 200),
                Location = new Point(50, 70),
                AutoSize = true
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

            // Name
            layout.Controls.Add(new Label() { Text = "Name:", Anchor = AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight }, 0, 0);
            txtName = new TextBox() { Width = 180 };
            layout.Controls.Add(txtName, 1, 0);

            // Age
            layout.Controls.Add(new Label() { Text = "Age:", Anchor = AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight }, 0, 1);
            numAge = new NumericUpDown() { Minimum = 0, Maximum = 120 };
            layout.Controls.Add(numAge, 1, 1);

            // Gender
            layout.Controls.Add(new Label() { Text = "Gender:", Anchor = AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight }, 0, 2);
            cmbGender = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new string[] { "Male", "Female" });
            layout.Controls.Add(cmbGender, 1, 2);

            // Phone
            layout.Controls.Add(new Label() { Text = "Phone:", Anchor = AnchorStyles.Right, TextAlign = ContentAlignment.MiddleRight }, 0, 3);
            txtPhone = new TextBox();
            layout.Controls.Add(txtPhone, 1, 3);

            // Save Button
            btnSave = new Button()
            {
                Text = "💾 Save",
                Width = 100,
                Height = 35,
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            layout.Controls.Add(new Label(), 0, 4); // Empty label to align the button
            layout.Controls.Add(btnSave, 1, 4);

            this.Controls.Add(layout);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int age = (int)numAge.Value;
            string gender = cmbGender.SelectedItem?.ToString();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "Data Source=clinic.db;";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Patients (Name, Age, Gender, Phone) VALUES (@Name, @Age, @Gender, @Phone)";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Patient registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtName.Clear();
            numAge.Value = 0;
            cmbGender.SelectedIndex = -1;
            txtPhone.Clear();
        }
    }
}
