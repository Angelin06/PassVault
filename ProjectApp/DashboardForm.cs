using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectApp
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

            this.mainLayout.BackColor = Color.Transparent;
            GradientHelper.ApplyFormGradient(this, Color.FromArgb(6, 30, 13), Color.FromArgb(10, 10, 10));
            GradientHelper.ApplyNeonButtonStyle(this);
        }

        private void btnAddPassword_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddPasswordForm())
            {
                addForm.StartPosition = FormStartPosition.CenterParent;
                addForm.ShowDialog(this);
            }
        }

        private void btnViewPasswords_Click(object sender, EventArgs e)
        {
            using (var viewForm = new ViewPasswordsForm())
            {
                viewForm.StartPosition = FormStartPosition.CenterParent;
                viewForm.LoadEntries(DataStore.Credentials);
                viewForm.ShowDialog(this);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}