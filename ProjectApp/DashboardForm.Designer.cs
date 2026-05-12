using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectApp
{
    partial class DashboardForm
    {
        private IContainer components = null;
        private TableLayoutPanel mainLayout;
        private Label labelTitle;
        private TableLayoutPanel buttonLayout;
        private Button btnAddPassword;
        private Button btnViewPasswords;
        private Button btnExit;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.mainLayout = new TableLayoutPanel();
            this.labelTitle = new Label();
            this.buttonLayout = new TableLayoutPanel();
            this.btnAddPassword = new Button();
            this.btnViewPasswords = new Button();
            this.btnExit = new Button();

            // 
            // DashboardForm
            // 
            this.SuspendLayout();
            this.ClientSize = new Size(420, 260);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.ForeColor = Color.WhiteSmoke;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // 
            // mainLayout
            // 
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.RowCount = 2;
            this.mainLayout.Padding = new Padding(20);
            this.mainLayout.BackColor = Color.FromArgb(45, 45, 48);
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); // title
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // buttons
            this.Controls.Add(this.mainLayout);

            // 
            // labelTitle
            // 
            this.labelTitle.Text = "Dashboard";
            this.labelTitle.Dock = DockStyle.Fill;
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.labelTitle.ForeColor = Color.FromArgb(57, 255, 20);
            this.labelTitle.Margin = new Padding(3, 3, 3, 10);
            this.mainLayout.Controls.Add(this.labelTitle, 0, 0);

            // 
            // buttonLayout
            // 
            this.buttonLayout.Dock = DockStyle.Fill;
            this.buttonLayout.ColumnCount = 1;
            this.buttonLayout.RowCount = 3;
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.buttonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.buttonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.buttonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.buttonLayout.Padding = new Padding(60, 10, 60, 10);
            this.buttonLayout.AutoSize = false;
            this.buttonLayout.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            this.mainLayout.Controls.Add(this.buttonLayout, 0, 1);

            // 
            // btnAddPassword
            // 
            this.btnAddPassword.Text = "Add Password";
            this.btnAddPassword.Dock = DockStyle.Fill;
            this.btnAddPassword.Margin = new Padding(6, 6, 6, 6);
            this.btnAddPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnAddPassword.FlatStyle = FlatStyle.Flat;
            this.btnAddPassword.FlatAppearance.BorderSize = 0;
            this.btnAddPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnAddPassword.BackColor = Color.FromArgb(63, 63, 70);
            this.btnAddPassword.ForeColor = Color.WhiteSmoke;
            this.btnAddPassword.Click += new EventHandler(this.btnAddPassword_Click);
            this.buttonLayout.Controls.Add(this.btnAddPassword, 0, 0);

            // 
            // btnViewPasswords
            // 
            this.btnViewPasswords.Text = "View Passwords";
            this.btnViewPasswords.Dock = DockStyle.Fill;
            this.btnViewPasswords.Margin = new Padding(6, 6, 6, 6);
            this.btnViewPasswords.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnViewPasswords.FlatStyle = FlatStyle.Flat;
            this.btnViewPasswords.FlatAppearance.BorderSize = 0;
            this.btnViewPasswords.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnViewPasswords.BackColor = Color.FromArgb(63, 63, 70);
            this.btnViewPasswords.ForeColor = Color.WhiteSmoke;
            this.btnViewPasswords.Click += new EventHandler(this.btnViewPasswords_Click);
            this.buttonLayout.Controls.Add(this.btnViewPasswords, 0, 1);

            // 
            // btnExit
            // 
            this.btnExit.Text = "Exit";
            this.btnExit.Dock = DockStyle.Fill;
            this.btnExit.Margin = new Padding(6, 6, 6, 6);
            this.btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnExit.BackColor = Color.FromArgb(63, 63, 70);
            this.btnExit.ForeColor = Color.WhiteSmoke;
            this.btnExit.Click += new EventHandler(this.btnExit_Click);
            this.buttonLayout.Controls.Add(this.btnExit, 0, 2);

            this.ResumeLayout(false);
        }
    }
}