using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectApp
{
    partial class ViewPasswordsForm
    {
        private IContainer components = null;
        private TableLayoutPanel mainLayout;
        private Label labelTitle;
        private TextBox txtSearch;
        private DataGridView dgvPasswords;
        private TableLayoutPanel buttonLayout;
        private Button btnDeleteSelected;
        private Button btnEdit; // added
        private Button btnBack;
        private Button btnShowPasswords;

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
            this.txtSearch = new TextBox();
            this.dgvPasswords = new DataGridView();
            this.buttonLayout = new TableLayoutPanel();
            this.btnDeleteSelected = new Button();
            this.btnEdit = new Button(); // added
            this.btnBack = new Button();
            this.btnShowPasswords = new Button();

            // 
            // ViewPasswordsForm
            // 
            this.SuspendLayout();
            this.ClientSize = new Size(640, 420);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.ForeColor = Color.WhiteSmoke;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "View Passwords";

            // 
            // mainLayout
            // 
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.RowCount = 4; // title, search, grid, buttons
            this.mainLayout.Padding = new Padding(16);
            this.mainLayout.BackColor = Color.FromArgb(45, 45, 48);
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));   // title
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));   // search
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // grid
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));   // buttons
            this.Controls.Add(this.mainLayout);

            // 
            // labelTitle
            // 
            this.labelTitle.Text = "View Passwords";
            this.labelTitle.Dock = DockStyle.Fill;
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.labelTitle.ForeColor = Color.FromArgb(57, 255, 20);
            this.labelTitle.Margin = new Padding(3, 3, 3, 6);
            this.mainLayout.Controls.Add(this.labelTitle, 0, 0);

            // 
            // txtSearch
            // 
            this.txtSearch.Dock = DockStyle.Fill;
            this.txtSearch.Margin = new Padding(6, 0, 6, 8);
            this.txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Text = "";
            this.txtSearch.BackColor = Color.FromArgb(37, 37, 38);
            this.txtSearch.ForeColor = Color.WhiteSmoke;
            this.txtSearch.BorderStyle = BorderStyle.FixedSingle;
            this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);
            this.mainLayout.Controls.Add(this.txtSearch, 0, 1);

            // 
            // dgvPasswords
            // 
            this.dgvPasswords.Dock = DockStyle.Fill;
            this.dgvPasswords.Margin = new Padding(6);
            this.dgvPasswords.AutoGenerateColumns = false;
            this.dgvPasswords.AllowUserToAddRows = false;
            this.dgvPasswords.AllowUserToDeleteRows = false;
            this.dgvPasswords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPasswords.MultiSelect = true;
            this.dgvPasswords.ReadOnly = true;
            this.dgvPasswords.RowHeadersVisible = false;
            this.dgvPasswords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPasswords.BackgroundColor = Color.FromArgb(37, 37, 38);
            this.dgvPasswords.GridColor = Color.DimGray;
            this.dgvPasswords.EnableHeadersVisualStyles = false;
            this.dgvPasswords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPasswords.BorderStyle = BorderStyle.None;

            // Columns
            var colWebsite = new DataGridViewTextBoxColumn();
            colWebsite.DataPropertyName = "Website";
            colWebsite.HeaderText = "Website";
            colWebsite.Name = "colWebsite";
            colWebsite.FillWeight = 35F;
            colWebsite.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.WhiteSmoke,
                SelectionBackColor = Color.FromArgb(63, 63, 70)
            };

            var colUsername = new DataGridViewTextBoxColumn();
            colUsername.DataPropertyName = "Username";
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.FillWeight = 30F;
            colUsername.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.WhiteSmoke,
                SelectionBackColor = Color.FromArgb(63, 63, 70)
            };

            var colPassword = new DataGridViewTextBoxColumn();
            colPassword.DataPropertyName = "MaskedPassword";
            colPassword.HeaderText = "Password";
            colPassword.Name = "colPassword";
            colPassword.FillWeight = 35F;
            colPassword.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.WhiteSmoke,
                SelectionBackColor = Color.FromArgb(63, 63, 70)
            };

            // Header style
            var headerStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.FromArgb(57, 255, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0)
            };

            colWebsite.HeaderCell.Style = headerStyle;
            colUsername.HeaderCell.Style = headerStyle;
            colPassword.HeaderCell.Style = headerStyle;

            this.dgvPasswords.Columns.AddRange(
                new DataGridViewColumn[] { colWebsite, colUsername, colPassword });

            this.mainLayout.Controls.Add(this.dgvPasswords, 0, 2);

            // 
            // buttonLayout
            // 
            this.buttonLayout.Dock = DockStyle.Fill;
            this.buttonLayout.ColumnCount = 4; // updated to include Edit
            this.buttonLayout.RowCount = 1;
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.buttonLayout.Padding = new Padding(40, 8, 40, 8);
            this.buttonLayout.Margin = new Padding(0);
            this.mainLayout.Controls.Add(this.buttonLayout, 0, 3);

            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Text = "Delete Selected";
            this.btnDeleteSelected.Dock = DockStyle.Fill;
            this.btnDeleteSelected.Margin = new Padding(6);
            this.btnDeleteSelected.FlatStyle = FlatStyle.Flat;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnDeleteSelected.BackColor = Color.FromArgb(63, 63, 70);
            this.btnDeleteSelected.ForeColor = Color.WhiteSmoke;
            this.btnDeleteSelected.Click += new EventHandler(this.btnDeleteSelected_Click);
            this.buttonLayout.Controls.Add(this.btnDeleteSelected, 0, 0);

            // 
            // btnEdit
            // 
            this.btnEdit.Text = "Edit Selected";
            this.btnEdit.Dock = DockStyle.Fill;
            this.btnEdit.Margin = new Padding(6);
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnEdit.BackColor = Color.FromArgb(63, 63, 70);
            this.btnEdit.ForeColor = Color.WhiteSmoke;
            this.btnEdit.Click += new EventHandler(this.btnEdit_Click);
            this.buttonLayout.Controls.Add(this.btnEdit, 1, 0);

            // 
            // btnShowPasswords
            // 
            this.btnShowPasswords.Text = "Show Passwords";
            this.btnShowPasswords.Dock = DockStyle.Fill;
            this.btnShowPasswords.Margin = new Padding(6);
            this.btnShowPasswords.FlatStyle = FlatStyle.Flat;
            this.btnShowPasswords.FlatAppearance.BorderSize = 0;
            this.btnShowPasswords.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnShowPasswords.BackColor = Color.FromArgb(63, 63, 70);
            this.btnShowPasswords.ForeColor = Color.WhiteSmoke;
            this.btnShowPasswords.Click += new EventHandler(this.btnShowPasswords_Click);
            this.buttonLayout.Controls.Add(this.btnShowPasswords, 2, 0);

            // 
            // btnBack
            // 
            this.btnBack.Text = "Back";
            this.btnBack.Dock = DockStyle.Fill;
            this.btnBack.Margin = new Padding(6);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(104, 104, 117);
            this.btnBack.BackColor = Color.FromArgb(63, 63, 70);
            this.btnBack.ForeColor = Color.WhiteSmoke;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);
            this.buttonLayout.Controls.Add(this.btnBack, 3, 0);

            this.ResumeLayout(false);
        }
    }
}