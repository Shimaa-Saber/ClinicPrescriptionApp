using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnRegister;

        public RegisterForm()
        {
            this.Text = "Register";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label()
            {
                Text = "📝 Register New User",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUsername = new Label()
            {
                Text = "Username:",
                Font = new Font("Segoe UI", 12),
                Location = new Point(40, 80)
            };
            txtUsername = new TextBox()
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(150, 75),
                Width = 220
            };

            Label lblPassword = new Label()
            {
                Text = "Password:",
                Font = new Font("Segoe UI", 12),
                Location = new Point(40, 130)
            };
            txtPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(150, 125),
                Width = 220,
                UseSystemPasswordChar = true
            };

            Label lblRole = new Label()
            {
                Text = "Role:",
                Font = new Font("Segoe UI", 12),
                Location = new Point(40, 180)
            };
            cmbRole = new ComboBox()
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(150, 175),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new string[] { "Admin", "Doctor", "Receptionist" });
            cmbRole.SelectedIndex = 0;

            btnRegister = new Button()
            {
                Text = "Register",
                Font = new Font("Segoe UI", 12),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 160,
                Height = 40,
                Location = new Point(140, 230)
            };
            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblRole);
            this.Controls.Add(cmbRole);
            this.Controls.Add(btnRegister);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and password are required.");
                return;
            }

            using (var connection = new SQLiteConnection("Data Source=clinic.db;Version=3;"))
            {
                connection.Open();
                var check = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username = @u", connection);
                check.Parameters.AddWithValue("@u", username);
                long exists = (long)check.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Username already exists.");
                    return;
                }

                var cmd = new SQLiteCommand("INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)", connection);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User registered successfully.");
            this.Close();
        }
    }
}
