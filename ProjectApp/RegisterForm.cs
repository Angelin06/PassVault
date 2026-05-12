using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProjectApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            this.mainLayout.BackColor = Color.Transparent;
            GradientHelper.ApplyFormGradient(this, Color.FromArgb(6, 30, 13), Color.FromArgb(10, 10, 10));
            GradientHelper.ApplyNeonButtonStyle(this);
        }

        public string Username => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            // Check if user exists
            var existingUser = DataStore.Credentials
                .FirstOrDefault(u => u.Website.ToLower() == username.ToLower());

            if (existingUser != null)
            {
                MessageBox.Show("User already exists!");
                return;
            }

            // Add user (IMPORTANT FIX)
            DataStore.Credentials.Add(new Credential
            {
                Website = username,
                Username = username,
                Password = password
            });

            MessageBox.Show("Registration successful!");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}