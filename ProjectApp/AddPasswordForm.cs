using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectApp
{
    public partial class AddPasswordForm : Form
    {
        private Credential _editingCredential;

        public AddPasswordForm()
        {
            InitializeComponent();

            this.mainLayout.BackColor = Color.Transparent;
            GradientHelper.ApplyFormGradient(this, Color.FromArgb(6, 30, 13), Color.FromArgb(10, 10, 10));
            GradientHelper.ApplyNeonButtonStyle(this);

            btnTogglePassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }

        public AddPasswordForm(Credential credential) : this()
        {
            if (credential == null) return;
            _editingCredential = credential;

            txtWebsite.Text = credential.Website;
            txtUsername.Text = credential.Username;
            txtPassword.Text = credential.Password;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var website = txtWebsite.Text.Trim();
            var user = txtUsername.Text.Trim();
            var pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(website) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please fill in Website, Username and Password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editingCredential != null)
            {
                _editingCredential.Website = website;
                _editingCredential.Username = user;
                _editingCredential.Password = pass;

                MessageBox.Show("Password updated successfully.", "Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            var credential = new Credential(website, user, pass);
            DataStore.Credentials.Add(credential);

            MessageBox.Show("Password Saved Successfully", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtWebsite.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtWebsite.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnTogglePassword.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }
    }
}