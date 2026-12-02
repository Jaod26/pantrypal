using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PantryPal
{
    public partial class Form1 : Form
    {
        // Id of the item that is selected in the grid (0 = nothing selected)
        private int selectedId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- When the form opens ----------
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.CreateDatabase();
                LoadItems("");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot connect to the database. Please make sure SQL Server LocalDB is installed.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Load the items into the DataGridView ----------
        private void LoadItems(string search)
        {
            List<GroceryItem> items = DatabaseHelper.GetItems(search);
            dgvItems.DataSource = items;

            // Make the column headers look nicer
            if (dgvItems.Columns["Id"] != null)
            {
                dgvItems.Columns["Id"].Visible = false;
            }
            if (dgvItems.Columns["Name"] != null)
            {
                dgvItems.Columns["Name"].HeaderText = "Item Name";
            }
            if (dgvItems.Columns["ExpirationDate"] != null)
            {
                dgvItems.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvItems.Columns["ExpirationDate"].DefaultCellStyle.Format = "MM/dd/yyyy";
            }

            // Color the rows: red = expired, yellow = nearly expired
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                GroceryItem item = row.DataBoundItem as GroceryItem;
                if (item == null)
                {
                    continue;
                }

                if (item.Status == "Expired")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (item.Status == "Nearly Expired")
                {
                    row.DefaultCellStyle.BackColor = Color.Khaki;
                }
            }

            ShowWarning();
        }

        // ---------- Warning message for expired / nearly expired products ----------
        private void ShowWarning()
        {
            List<GroceryItem> allItems = DatabaseHelper.GetItems("");
            int expired = 0;
            int nearly = 0;

            foreach (GroceryItem item in allItems)
            {
                if (item.Status == "Expired")
                {
                    expired++;
                }
                else if (item.Status == "Nearly Expired")
                {
                    nearly++;
                }
            }

            if (expired > 0 || nearly > 0)
            {
                lblWarning.Text = "WARNING: " + expired + " expired item(s) and " + nearly + " nearly expired item(s)!";
            }
            else
            {
                lblWarning.Text = "";
            }
        }

        // ---------- Get and check the input of the user ----------
        private GroceryItem GetItemFromInputs()
        {
            string name = txtName.Text.Trim();
            if (name == "")
            {
                throw new InvalidItemException("Please enter the item name.");
            }
            if (name.Length > 100)
            {
                throw new InvalidItemException("The item name is too long (maximum of 100 characters).");
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                throw new InvalidItemException("Quantity must be a whole number.");
            }
            if (quantity <= 0 || quantity > 9999)
            {
                throw new InvalidItemException("Quantity must be from 1 to 9999.");
            }

            GroceryItem item = new GroceryItem();
            item.Name = name;
            item.Quantity = quantity;
            item.ExpirationDate = dtpExpiration.Value.Date;
            return item;
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtName.Clear();
            txtQuantity.Clear();
            dtpExpiration.Value = DateTime.Today;
            txtName.Focus();
        }

        // ---------- Add ----------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                GroceryItem item = GetItemFromInputs();
                DatabaseHelper.AddItem(item);
                MessageBox.Show("Item added successfully!", "PantryPal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadItems(txtSearch.Text.Trim());
            }
            catch (InvalidItemException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Update ----------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please click an item in the list first.", "PantryPal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                GroceryItem item = GetItemFromInputs();
                item.Id = selectedId;
                DatabaseHelper.UpdateItem(item);
                MessageBox.Show("Item updated successfully!", "PantryPal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadItems(txtSearch.Text.Trim());
            }
            catch (InvalidItemException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Delete ----------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please click an item in the list first.", "PantryPal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteItem(selectedId);
                    ClearInputs();
                    LoadItems(txtSearch.Text.Trim());
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------- Clear ----------
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        // ---------- Search ----------
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LoadItems(txtSearch.Text.Trim());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
                LoadItems("");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- When a row in the grid is clicked, show it in the textboxes ----------
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            GroceryItem item = dgvItems.Rows[e.RowIndex].DataBoundItem as GroceryItem;
            if (item == null)
            {
                return;
            }

            selectedId = item.Id;
            txtName.Text = item.Name;
            txtQuantity.Text = item.Quantity.ToString();

            // Keep the date inside the range of the DateTimePicker
            DateTime date = item.ExpirationDate;
            if (date < dtpExpiration.MinDate)
            {
                date = dtpExpiration.MinDate;
            }
            if (date > dtpExpiration.MaxDate)
            {
                date = dtpExpiration.MaxDate;
            }
            dtpExpiration.Value = date;
        }

        // ---------- Export to a CSV file using StreamWriter ----------
        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV file (*.csv)|*.csv";
            saveDialog.FileName = "PantryPal_Items.csv";

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<GroceryItem> items = DatabaseHelper.GetItems("");
                StreamWriter writer = new StreamWriter(saveDialog.FileName);
                try
                {
                    writer.WriteLine("Item Name,Quantity,Expiration Date,Status");
                    foreach (GroceryItem item in items)
                    {
                        // Quotes around the name so commas inside the name do not break the file
                        writer.WriteLine("\"" + item.Name.Replace("\"", "\"\"") + "\"," + item.Quantity + "," +
                                         item.ExpirationDate.ToString("MM/dd/yyyy") + "," + item.Status);
                    }
                }
                finally
                {
                    writer.Close();
                }
                MessageBox.Show("File saved successfully!", "PantryPal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Cannot save the file. Maybe it is open in another program.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You do not have permission to save in that folder.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
