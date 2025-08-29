using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicApp
{
    public partial class FindPatientForm : Form
    {
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView gridResults;

        public FindPatientForm()
        {
            this.Text = "Find Patient Record";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            Label lbl = new Label()
            {
                Text = "Search by Name:",
                Location = new Point(30, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 14)
            };

            txtSearch = new TextBox()
            {
                Location = new Point(200, 25),
                Width = 400,
                Font = new Font("Segoe UI", 14)
            };

            btnSearch = new Button()
            {
                Text = "Search",
                Location = new Point(620, 25),
                Width = 120,
                Height = 38,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.LightSteelBlue,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += BtnSearch_Click;

            gridResults = new DataGridView()
            {
                Location = new Point(30, 80),
                Size = new Size(this.ClientSize.Width - 60, this.ClientSize.Height - 120),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.WhiteSmoke,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false
            };
            gridResults.CellClick += gridResults_CellClick;

            gridResults.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle()
            {
                BackColor = Color.LightSteelBlue,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.Black,
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            gridResults.DefaultCellStyle = new DataGridViewCellStyle()
            {
                SelectionBackColor = Color.SteelBlue,
                SelectionForeColor = Color.White,
                BackColor = Color.White
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(gridResults);

            this.Resize += (s, e) =>
            {
                gridResults.Size = new Size(this.ClientSize.Width - 60, this.ClientSize.Height - 120);
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadAllPatients();
        }

        private void LoadAllPatients()
        {
            using (var connection = new SQLiteConnection("Data Source=clinic.db;Version=3;"))
            {
                connection.Open();
                string query = "SELECT * FROM Patients";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    var adapter = new SQLiteDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    gridResults.DataSource = dt;
                }
            }

            if (gridResults.Columns.Contains("PatientID"))
                gridResults.Columns["PatientID"].Visible = false;

            if (!gridResults.Columns.Contains("Edit"))
            {
                var btnEdit = new DataGridViewButtonColumn()
                {
                    Name = "Edit",
                    Text = "✏️ Edit",
                    UseColumnTextForButtonValue = true
                };
                gridResults.Columns.Add(btnEdit);
            }

            if (!gridResults.Columns.Contains("Delete"))
            {
                var btnDelete = new DataGridViewButtonColumn()
                {
                    Name = "Delete",
                    Text = "🗑 Delete",
                    UseColumnTextForButtonValue = true
                };
                gridResults.Columns.Add(btnDelete);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            string query = string.IsNullOrEmpty(searchTerm)
                ? "SELECT * FROM Patients"
                : "SELECT * FROM Patients WHERE Name LIKE @searchTerm";

            using (var connection = new SQLiteConnection("Data Source=clinic.db;Version=3;"))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(searchTerm))
                        command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    var adapter = new SQLiteDataAdapter(command);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    gridResults.DataSource = dt;
                }
            }

            if (gridResults.Columns.Contains("PatientID"))
                gridResults.Columns["PatientID"].Visible = false;
        }

        private void gridResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var dt = (DataTable)gridResults.DataSource;

           
            if (e.RowIndex >= dt.Rows.Count || dt.Rows[e.RowIndex].RowState == DataRowState.Detached)
                return;

            int patientId = Convert.ToInt32(dt.Rows[e.RowIndex]["PatientID"]);


            if (gridResults.Columns[e.ColumnIndex].Name == "Edit")
            {
                string currentName = dt.Rows[e.RowIndex]["Name"].ToString();
                int currentAge = Convert.ToInt32(dt.Rows[e.RowIndex]["Age"]);
                string currentPhone = dt.Columns.Contains("Phone") ? dt.Rows[e.RowIndex]["Phone"].ToString() : "";

                var editForm = new EditPatientForm(patientId, currentName, currentAge, currentPhone);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadAllPatients();
                }
            }

            else if (gridResults.Columns[e.ColumnIndex].Name == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this patient?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var conn = new SQLiteConnection("Data Source=clinic.db;Version=3;"))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Patients WHERE PatientID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", patientId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Patient deleted successfully.");
                    LoadAllPatients();
                }
            }
        }
    }
}
