using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectApp
{
    partial class AddPasswordForm
    {
        private IContainer components = null;
        private TableLayoutPanel mainLayout;
        private Label labelTitle;
        private TableLayoutPanel inputLayout;
        private Label labelWebsite;
        private TextBox txtWebsite;
        private Label labelUsername;
        private TextBox txtUsername;
        private Label labelPassword;
        private Panel pnlPasswordContainer;
        private TextBox txtPassword;
        private Button btnTogglePassword;
        private TableLayoutPanel buttonLayout;
        private Button btnSave;
        private Button btnBack;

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
            this.inputLayout = new TableLayoutPanel();
            this.labelWebsite = new Label();
            this.txtWebsite = new TextBox();
            this.labelUsername = new Label();
            this.txtUsername = new TextBox();
            this.labelPassword = new Label();
            this.pnlPasswordContainer = new Panel();
            this.txtPassword = new TextBox();
            this.btnTogglePassword = new Button();
            this.buttonLayout = new TableLayoutPanel();
            this.btnSave = new Button();
            this.btnBack = new Button();

            // 
            // AddPasswordForm
            // 
            this.SuspendLayout();
            this.ClientSize = new Size(460, 300);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.ForeColor = Color.WhiteSmoke;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Add Password";

            // 
            // mainLayout
            // 
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.RowCount = 3;
            this.mainLayout.Padding = new Padding(20);
            this.mainLayout.BackColor = Color.FromArgb(45, 45, 48);
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));  // title
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // inputs
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));  // buttons
            this.Controls.Add(this.mainLayout);

            // 
            // labelTitle
            // 
            this.labelTitle.Text = "Add Password";
            this.labelTitle.Dock = DockStyle.Fill;
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.labelTitle.ForeColor = Color.FromArgb(57, 255, 20); // neon green heading
            this.labelTitle.Margin = new Padding(3, 3, 3, 10);
            this.mainLayout.Controls.Add(this.labelTitle, 0, 0);

            // 
            // inputLayout
            // 
            this.inputLayout.Dock = DockStyle.Fill;
            this.inputLayout.ColumnCount = 2;
            this.inputLayout.RowCount = 3;
            this.inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F)); // labels
            this.inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));  // inputs
            this.inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.inputLayout.Margin = new Padding(10, 0, 10, 0);
            this.mainLayout.Controls.Add(this.inputLayout, 0, 1);

            // 
            // labelWebsite
            // 
            this.labelWebsite.Text = "Website";
            this.labelWebsite.TextAlign = ContentAlignment.MiddleLeft;
            this.labelWebsite.Dock = DockStyle.Fill;
            this.labelWebsite.Margin = new Padding(3, 6, 3, 3);
            this.labelWebsite.ForeColor = Color.Gainsboro;
            this.labelWebsite.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.inputLayout.Controls.Add(this.labelWebsite, 0, 0);

            // 
            // txtWebsite
            // 
            this.txtWebsite.Dock = DockStyle.Fill;
            this.txtWebsite.Margin = new Padding(6, 6, 6, 6);
            this.txtWebsite.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtWebsite.TabIndex = 0;
            this.txtWebsite.BackColor = Color.FromArgb(37, 37, 38);
            this.txtWebsite.ForeColor = Color.WhiteSmoke;
            this.txtWebsite.BorderStyle = BorderStyle.FixedSingle;
            this.inputLayout.Controls.Add(this.txtWebsite, 1, 0);

            // 
            // labelUsername
            // 
            this.labelUsername.Text = "Username";
            this.labelUsername.TextAlign = ContentAlignment.MiddleLeft;
            this.labelUsername.Dock = DockStyle.Fill;
            this.labelUsername.Margin = new Padding(3, 3, 3, 3);
            this.labelUsername.ForeColor = Color.Gainsboro;
            this.labelUsername.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.inputLayout.Controls.Add(this.labelUsername, 0, 1);

            // 
            // txtUsername
            // 
            this.txtUsername.Dock = DockStyle.Fill;
            this.txtUsername.Margin = new Padding(6, 6, 6, 6);
            this.txtUsername.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtUsername.TabIndex = 1;
            this.txtUsername.BackColor = Color.FromArgb(37, 37, 38);
            this.txtUsername.ForeColor = Color.WhiteSmoke;
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            this.inputLayout.Controls.Add(this.txtUsername, 1, 1);

            // 
            // labelPassword
            // 
            this.labelPassword.Text = "Password";
            this.labelPassword.TextAlign = ContentAlignment.MiddleLeft;
            this.labelPassword.Dock = DockStyle.Fill;
            this.labelPassword.Margin = new Padding(3, 3, 3, 3);
            this.labelPassword.ForeColor = Color.Gainsboro;
            this.labelPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.inputLayout.Controls.Add(this.labelPassword, 0, 2);

            // 
            // pnlPasswordContainer
            // 
            this.pnlPasswordContainer.Dock = DockStyle.Fill;
            this.pnlPasswordContainer.Margin = new Padding(6, 6, 6, 6);
            this.pnlPasswordContainer.BackColor = Color.FromArgb(37, 37, 38);
            this.pnlPasswordContainer.Padding = new Padding(0);
            this.pnlPasswordContainer.BorderStyle = BorderStyle.None;

            // 
            // txtPassword
            // 
            this.txtPassword.Dock = DockStyle.Fill;
            this.txtPassword.Margin = new Padding(0);
            this.txtPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TabIndex = 2;
            this.txtPassword.BackColor = Color.FromArgb(37, 37, 38);
            this.txtPassword.ForeColor = Color.WhiteSmoke;
            this.txtPassword.BorderStyle = BorderStyle.None;

            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.Dock = DockStyle.Right;
            this.btnTogglePassword.Width = 36;
            this.btnTogglePassword.FlatStyle = FlatStyle.Flat;
            this.btnTogglePassword.FlatAppearance.BorderSize = 0;
            this.btnTogglePassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnTogglePassword.BackColor = Color.FromArgb(63, 63, 70);
            this.btnTogglePassword.ForeColor = Color.WhiteSmoke;
            this.btnTogglePassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnTogglePassword.Text = "👁";
            this.btnTogglePassword.TabIndex = 3;
            this.btnTogglePassword.Click += new EventHandler(this.btnTogglePassword_Click);

            // Add controls to password panel (txt on left, button docked right)
            this.pnlPasswordContainer.Controls.Add(this.txtPassword);
            this.pnlPasswordContainer.Controls.Add(this.btnTogglePassword);

            // Add password panel to layout
            this.inputLayout.Controls.Add(this.pnlPasswordContainer, 1, 2);

            // 
            // buttonLayout
            // 
            this.buttonLayout.Dock = DockStyle.Fill;
            this.buttonLayout.ColumnCount = 2;
            this.buttonLayout.RowCount = 1;
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.buttonLayout.Padding = new Padding(60, 10, 60, 10);
            this.buttonLayout.Margin = new Padding(0);
            this.mainLayout.Controls.Add(this.buttonLayout, 0, 2);

            // 
            // btnBack
            // 
            this.btnBack.Text = "Back";
            this.btnBack.Dock = DockStyle.Fill;
            this.btnBack.Margin = new Padding(6, 6, 6, 6);
            this.btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnBack.BackColor = Color.FromArgb(63, 63, 70);
            this.btnBack.ForeColor = Color.WhiteSmoke;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);
            this.buttonLayout.Controls.Add(this.btnBack, 0, 0);

            // 
            // btnSave
            // 
            this.btnSave.Text = "Save";
            this.btnSave.Dock = DockStyle.Fill;
            this.btnSave.Margin = new Padding(6, 6, 6, 6);
            this.btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnSave.BackColor = Color.FromArgb(63, 63, 70);
            this.btnSave.ForeColor = Color.WhiteSmoke;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            this.buttonLayout.Controls.Add(this.btnSave, 1, 0);

            this.ResumeLayout(false);
        }
    }
}