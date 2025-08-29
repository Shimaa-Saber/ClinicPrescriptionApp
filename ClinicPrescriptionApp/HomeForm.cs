using ClinicPrescription;
using ClinicPrescriptionApp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicApp
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            InitializeHomeUI();
        }

        private void InitializeHomeUI()
        {
            this.Text = "Clinic Home";
            this.Size = new Size(800, 500);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            TableLayoutPanel panel = new TableLayoutPanel
            {
                RowCount = 2,
                ColumnCount = 3,
                Dock = DockStyle.Fill,
                Padding = new Padding(40),
            };

            panel.ColumnStyles.Clear();
            for (int i = 0; i < 3; i++)
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));

            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            var btnFind = CreateButton("Find Patient Record", "🔍");
            btnFind.Click += (s, e) =>
            {
                new FindPatientForm().ShowDialog();
            };
            panel.Controls.Add(btnFind, 0, 0);

            var registerButton = CreateButton("Register a Patient", "🧍");
            registerButton.Click += RegisterPatientButton_Click;
            panel.Controls.Add(registerButton, 1, 0);

            // Write Prescription
            var writePrescriptionButton = CreateButton("Write Prescription", "💊");
            writePrescriptionButton.Click += (s, e) =>
            {
                var form = new WritePrescriptionForm();
                form.ShowDialog();
            };
            panel.Controls.Add(writePrescriptionButton, 2, 0);

            // View Prescriptions
            var btnViewPrescriptions = CreateButton("View Prescriptions", "📜");
            btnViewPrescriptions.Click += (s, e) =>
            {
                var form = new ViewPrescriptionsForm();
                form.ShowDialog();
            };
            panel.Controls.Add(btnViewPrescriptions, 0, 1);

            // Add Medicines
            var btnAddMedicines = CreateButton("Add Medicines", "💾");
            btnAddMedicines.Click += (s, e) =>
            {
                var form = new AddMedicineForm();
                form.ShowDialog();
            };
            panel.Controls.Add(btnAddMedicines, 1, 1);

            // Settings
            var btnSettings = CreateButton("View Medicines", "💊");
            btnSettings.Click += (s, e) =>
            {
                var form = new ViewMedicinesForm();
                form.ShowDialog();
            };
            panel.Controls.Add(btnSettings, 2, 1);


            this.Controls.Add(panel);
        }

        private Button CreateButton(string text, string emoji)
        {
            var button = new Button();

          
            button.Text = $"{emoji}\n{text}";
            button.TextAlign = ContentAlignment.MiddleCenter;

           
            button.Font = new Font("Segoe UI Emoji", 16, FontStyle.Regular);

       
            button.AutoSize = false;
            button.Size = new Size(800, 600);
            button.BackColor = Color.LightSteelBlue;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Margin = new Padding(10);

            return button;
        }

        private void RegisterPatientButton_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterPatientForm();
            registerForm.ShowDialog();
        }

        private void BtnFindPatient_Click(object sender, EventArgs e)
        {
            var findForm = new FindPatientForm();
            findForm.ShowDialog();
        }


    }
}
