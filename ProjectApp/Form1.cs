using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProjectApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // let the gradient show through and apply it
            this.mainLayout.BackColor = Color.Transparent;
            GradientHelper.ApplyFormGradient(this, Color.FromArgb(6, 30, 13), Color.FromArgb(10, 10, 10));
            GradientHelper.ApplyNeonButtonStyle(this);
        }

        // Simple click handler for demonstration. Replace with real authentication logic.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUsername.Text.Trim();
            var pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            var validUser = DataStore.Credentials.FirstOrDefault(u =>
                u.Website.ToLower() == user.ToLower() &&
                u.Password == pass
            );

            if (validUser != null)
            {
                var dashboard = new DashboardForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials.");
            }
        }

        // Opens the registration form when the register link is clicked.
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var reg = new RegisterForm())
            {
                reg.StartPosition = FormStartPosition.CenterParent;
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    // reg exposes Username and Password; in a real app persist the user.
                    MessageBox.Show($"User '{reg.Username}' registered successfully.", "Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
