using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicPrescription
{
    public partial class AddMedicineForm : Form
    {
        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Button btnSave;

        public AddMedicineForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Add New Medicine";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label()
            {
                Text = "Add Medicine",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(125, 20),
                ForeColor = Color.FromArgb(45, 45, 48)
            };

            lblName = new Label()
            {
                Text = "Medicine Name:",
                Location = new Point(40, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtName = new TextBox()
            {
                Location = new Point(160, 77),
                Size = new Size(180, 27),
                Font = new Font("Segoe UI", 10)
            };

            btnSave = new Button()
            {
                Text = "Save",
                Location = new Point(140, 140),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(btnSave);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a medicine name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection("Data Source=clinic.db"))
                {
                    connection.Open();
                    string insertQuery = "INSERT INTO Medicines (Name) VALUES (@Name)";
                    using (var command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Medicine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Clear();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
