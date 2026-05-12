using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProjectApp
{
    public partial class ViewPasswordsForm : Form
    {
        private BindingList<Credential> _items;
        private bool _showPasswords = false;

        public ViewPasswordsForm()
        {
            InitializeComponent();
            this.Load += ViewPasswordsForm_Load;

            this.mainLayout.BackColor = Color.Transparent;
            GradientHelper.ApplyFormGradient(this, Color.FromArgb(6, 30, 13), Color.FromArgb(10, 10, 10));
            GradientHelper.ApplyNeonButtonStyle(this);   
        }

        private void ViewPasswordsForm_Load(object sender, EventArgs e)
        {
            // Bind directly to DataStore
            _items = new BindingList<Credential>(DataStore.Credentials.ToList());
            dgvPasswords.AutoGenerateColumns = false;
            dgvPasswords.Columns.Clear();

            // Website column
            dgvPasswords.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Website",
                DataPropertyName = "Website",
                Name = "colWebsite"
            });

            // Username column
            dgvPasswords.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Username",
                DataPropertyName = "Username",
                Name = "colUsername"
            });

            // Password column - bind to MaskedPassword for display (keep AutoGenerateColumns = false)
            dgvPasswords.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Password",
                DataPropertyName = "MaskedPassword",
                Name = "colPassword"
            });

            // --- Dark theme styling for the grid (background, text, grid lines, headers) ---
            dgvPasswords.EnableHeadersVisualStyles = false;
            dgvPasswords.BackgroundColor = Color.FromArgb(37, 37, 38);
            dgvPasswords.GridColor = Color.DimGray;
            dgvPasswords.BorderStyle = BorderStyle.None;

            var headerStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.FromArgb(57, 255, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0),
                SelectionBackColor = Color.FromArgb(45, 45, 48),
                SelectionForeColor = Color.WhiteSmoke
            };
            dgvPasswords.ColumnHeadersDefaultCellStyle = headerStyle;

            // Default cell style for all columns (ensures readable text and dark background)
            var cellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.WhiteSmoke,
                SelectionBackColor = Color.FromArgb(63, 63, 70),
                SelectionForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
            foreach (DataGridViewColumn c in dgvPasswords.Columns)
            {
                c.DefaultCellStyle = cellStyle;
            }

            // Bind data
            dgvPasswords.DataSource = DataStore.Credentials;

            dgvPasswords.ClearSelection();
            dgvPasswords.Refresh();
        }

        /// <summary>
        /// Loads the given credentials into the form's data grid or binding list.
        /// </summary>
        public void LoadEntries(BindingList<Credential> credentials)
        {
            // Assuming _items is the BindingList<Credential> used for the DataGridView
            _items = credentials;
            dgvPasswords.DataSource = _items;
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvPasswords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more rows to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedCount = dgvPasswords.SelectedRows.Count;
            var confirm = MessageBox.Show(
                $"Delete {selectedCount} selected entr{(selectedCount == 1 ? "y" : "ies")}? This cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            // Collect credentials from selected rows
            var toRemove = dgvPasswords.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(r => r.DataBoundItem as Credential)
                .Where(c => c != null)
                .ToList();

            if (toRemove.Count == 0)
            {
                MessageBox.Show("No valid credential selected.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Remove from shared store
            foreach (var cred in toRemove)
            {
                DataStore.Credentials.Remove(cred);
            }

            // Refresh grid by rebinding the updated list
            dgvPasswords.ClearSelection();
            dgvPasswords.DataSource = null;
            dgvPasswords.DataSource = DataStore.Credentials;
            dgvPasswords.Refresh();

            MessageBox.Show($"{toRemove.Count} entr{(toRemove.Count == 1 ? "y" : "ies")} deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPasswords.SelectedRows.Count != 1)
            {
                MessageBox.Show("Please select a single row to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvPasswords.SelectedRows[0];
            var cred = row.DataBoundItem as Credential;
            if (cred == null)
            {
                MessageBox.Show("Selected item is invalid.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var editForm = new AddPasswordForm(cred))
            {
                editForm.StartPosition = FormStartPosition.CenterParent;
                var dr = editForm.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    // Refresh grid to show updated values
                    dgvPasswords.ClearSelection();
                    dgvPasswords.DataSource = null;
                    dgvPasswords.DataSource = DataStore.Credentials;
                    dgvPasswords.Refresh();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShowPasswords_Click(object sender, EventArgs e)
        {
            // Toggle flag
            _showPasswords = !_showPasswords;

            // Switch which property the password column is bound to
            var col = dgvPasswords.Columns["colPassword"];
            if (col != null)
                col.DataPropertyName = _showPasswords ? "Password" : "MaskedPassword";

            // Update the button text (prefer the sender if it's the button)
            var btn = sender as Button;
            if (btn != null)
                btn.Text = _showPasswords ? "Hide Passwords" : "Show Passwords";
            else
            {
                var found = this.Controls.Find("btnShowPasswords", true).FirstOrDefault() as Button;
                if (found != null)
                    found.Text = _showPasswords ? "Hide Passwords" : "Show Passwords";
            }

            // Refresh grid so the displayed cells update to the newly selected property
            dgvPasswords.Refresh();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var query = txtSearch.Text?.Trim();
            if (string.IsNullOrEmpty(query))
            {
                // Show all entries
                dgvPasswords.DataSource = null;
                dgvPasswords.DataSource = DataStore.Credentials;
                dgvPasswords.Refresh();
                return;
            }

            // Filter by Website (case-insensitive)
            var filtered = DataStore.Credentials
                .Where(c => !string.IsNullOrEmpty(c?.Website)
                            && c.Website.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            dgvPasswords.DataSource = null;
            dgvPasswords.DataSource = filtered;
            dgvPasswords.Refresh();
        }
    }
}