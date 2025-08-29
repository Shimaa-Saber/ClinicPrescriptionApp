using ClinicApp;
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicPrescriptionApp
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;

        public LoginForm()
        {
            this.Text = "Login";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            var panel = new Panel()
            {
                Size = new Size(400, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panel.Location = new Point(
                (this.ClientSize.Width - panel.Width) / 2,
                (this.ClientSize.Height - panel.Height) / 2
            );
            panel.Anchor = AnchorStyles.None;
            this.Controls.Add(panel);

            Label lblTitle = new Label()
            {
                Text = "🔐 Login",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(140, 20),
                AutoSize = true
            };

            Label lblUsername = new Label()
            {
                Text = "Username:",
                Font = new Font("Segoe UI", 12),
                Location = new Point(30, 80)
            };
            txtUsername = new TextBox()
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(130, 75),
                Width = 220
            };

            Label lblPassword = new Label()
            {
                Text = "Password:",
                Font = new Font("Segoe UI", 12),
                Location = new Point(30, 130)
            };
            txtPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(130, 125),
                Width = 220,
                UseSystemPasswordChar = true
            };

            btnLogin = new Button()
            {
                Text = "Login",
                Font = new Font("Segoe UI", 12),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(50, 200),
                Width = 120,
                Height = 40
            };
            btnLogin.Click += BtnLogin_Click;

            btnRegister = new Button()
            {
                Text = "Register",
                Font = new Font("Segoe UI", 12),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(220, 200),
                Width = 120,
                Height = 40
            };
            btnRegister.Click += (s, e) =>
            {
                new RegisterForm().ShowDialog();
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblUsername);
            panel.Controls.Add(txtUsername);
            panel.Controls.Add(lblPassword);
            panel.Controls.Add(txtPassword);
            panel.Controls.Add(btnLogin);
            panel.Controls.Add(btnRegister);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            using (var connection = new SQLiteConnection("Data Source=clinic.db;Version=3;"))
            {
                connection.Open();
                var cmd = new SQLiteCommand("SELECT Role FROM Users WHERE Username = @u AND Password = @p", connection);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                var role = cmd.ExecuteScalar();

                if (role != null)
                {
                    MessageBox.Show($"Welcome, {username}!", "Login Successful");
                    // Open main app form here if needed
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }
        }
    }
}
