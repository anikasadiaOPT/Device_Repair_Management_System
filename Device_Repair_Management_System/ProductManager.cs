using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Repair_Management_System
{
    public partial class ProductManager : Form
    {
        public ProductManager()
        {
            InitializeComponent();
            dgvParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LoadParts();
        }

        // Load all parts or filtered by search
        internal void LoadParts(string searchText = null)
        {
            try
            {
                DataTable dt = ProductDBHelper.GetParts(searchText);

                // Important: Clear previous binding first
                dgvParts.DataSource = null;
                dgvParts.DataSource = dt;

                // Column formatting
                if (dgvParts.Columns.Contains("PartCode"))
                    dgvParts.Columns["PartCode"].Width = 80;

                if (dgvParts.Columns.Contains("PartName"))
                    dgvParts.Columns["PartName"].Width = 180;

                if (dgvParts.Columns.Contains("CurrentStock"))
                    dgvParts.Columns["CurrentStock"].Width = 100;

                if (dgvParts.Columns.Contains("MinStockAlert"))
                    dgvParts.Columns["MinStockAlert"].Width = 110;

                if (dgvParts.Columns.Contains("LastUpdated"))
                    dgvParts.Columns["LastUpdated"].DefaultCellStyle.Format = "dd-MMM-yy HH:mm";

                // Low stock highlighting
                foreach (DataGridViewRow row in dgvParts.Rows)
                {
                    if (row.Cells["CurrentStock"].Value != null &&
                        row.Cells["MinStockAlert"].Value != null)
                    {
                        if (int.TryParse(row.Cells["CurrentStock"].Value.ToString(), out int stock) &&
                            int.TryParse(row.Cells["MinStockAlert"].Value.ToString(), out int min))
                        {
                            row.DefaultCellStyle.BackColor = (stock <= min)
                                ? Color.LightPink
                                : Color.White;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading parts:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Search button
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadParts(txtSearch.Text.Trim());
        }

        // Refresh / Show All button
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadParts();
        }

        // Update stock
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to update.", "No Selection");
                return;
            }

            try
            {
                DataGridViewRow row = dgvParts.SelectedRows[0];
                string partCode = row.Cells["PartCode"]?.Value?.ToString()?.Trim() ?? "";
                string partName = row.Cells["PartName"]?.Value?.ToString() ?? "selected part";

                if (string.IsNullOrWhiteSpace(partCode))
                {
                    MessageBox.Show("Cannot update — part code is missing.", "Invalid Data");
                    return;
                }

                int newStock = (int)nudCurrentStock.Value;

                bool success = ProductDBHelper.UpdatePartStock(partCode, newStock);

                if (success)
                {
                    MessageBox.Show($"Stock updated to {newStock} for {partName}", "Success");
                    LoadParts(txtSearch.Text); // refresh
                }
                else
                {
                    MessageBox.Show("Update did not affect any records.\nPossible reasons:\n• Part no longer exists\n• Database issue",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            BtnUpdate_Click(sender, e); // currently same behavior — can be extended later
        }

        // Delete selected part
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to delete.", "No Selection");
                return;
            }

            DataGridViewRow row = dgvParts.SelectedRows[0];
            string partCode = row.Cells["PartCode"]?.Value?.ToString()?.Trim() ?? "";
            string partName = row.Cells["PartName"]?.Value?.ToString() ?? "this part";

            if (string.IsNullOrWhiteSpace(partCode))
            {
                MessageBox.Show("Cannot delete — part code is missing.", "Invalid Data");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{partName}' (code: {partCode})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                bool success = ProductDBHelper.DeletePart(partCode);

                if (success)
                {
                    MessageBox.Show($"'{partName}' deleted successfully.", "Deleted");
                    LoadParts(txtSearch.Text); // refresh
                    // Clear detail panel
                    txtPartCode.Clear();
                    txtPartName.Clear();
                    nudCurrentStock.Value = 0;
                }
                else
                {
                    MessageBox.Show("Delete operation did not affect any records.\nThe part may have already been removed.",
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvParts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0) return;

            var row = dgvParts.SelectedRows[0];
            txtPartCode.Text = row.Cells["PartCode"].Value?.ToString();
            txtPartName.Text = row.Cells["PartName"].Value?.ToString();
            decimal stock = 0;
            if (row.Cells["CurrentStock"].Value != null)
                stock = Convert.ToDecimal(row.Cells["CurrentStock"].Value);
            nudCurrentStock.Value = Math.Min(nudCurrentStock.Maximum, Math.Max(nudCurrentStock.Minimum, stock));
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            // Live search (debouncing can be added later if performance becomes issue)
            LoadParts(txtSearch.Text);
        }

        private void NudCurrentStock_ValueChanged(object sender, EventArgs e)
        {
            // Optional: can add visual feedback or validation here later
        }

        private void BtnAddPart_Click(object sender, EventArgs e)
        {
            // Placeholder — implement AddNewPartForm later
            /*
            using (var form = new AddNewPartForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadParts(txtSearch.Text);
                }
            }
            */
            MessageBox.Show("Add new part feature coming soon.", "Info");
        }

        
        private void ProductManager_Load(object sender, EventArgs e)
        {
            // Already called in constructor → can remove or keep as fallback
        }

        private void ProductManager_Load_1(object sender, EventArgs e) { }
        private void btnRefresh_Click_1(object sender, EventArgs e) { }

        private void dgvParts_SelectionChanged(object sender, EventArgs e)
        {
            // Prevent running during initial load or mass updates
            if (dgvParts.SelectedRows.Count == 0)
            {
                txtPartCode.Clear();
                txtPartName.Clear();
                nudCurrentStock.Value = 0m;
                return;
            }

            try
            {
                var row = dgvParts.SelectedRows[0];

                // Use safe access with null checks
                txtPartCode.Text = row.Cells["PartCode"]?.Value?.ToString()?.Trim() ?? "";
                txtPartName.Text = row.Cells["PartName"]?.Value?.ToString()?.Trim() ?? "";

                // Stock – more careful conversion
                var stockCell = row.Cells["CurrentStock"]?.Value;
                if (stockCell != null && decimal.TryParse(stockCell.ToString(), out decimal stockValue))
                {
                    nudCurrentStock.Value = stockValue;
                }
                else
                {
                    nudCurrentStock.Value = 0m;
                }
            }
            catch (Exception ex)
            {
                // In case of column name mismatch or data error
                MessageBox.Show("Error filling details:\n" + ex.Message, "Selection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}