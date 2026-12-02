using System.Drawing;
using System.Windows.Forms;

namespace PantryPal
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblWarning;
        private GroupBox grpDetails;
        private Label lblName;
        private TextBox txtName;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Label lblExpiration;
        private DateTimePicker dtpExpiration;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private GroupBox grpSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Button btnExport;
        private Label lblLegend;
        private DataGridView dgvItems;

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
            this.lblTitle = new Label();
            this.lblWarning = new Label();
            this.grpDetails = new GroupBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblQuantity = new Label();
            this.txtQuantity = new TextBox();
            this.lblExpiration = new Label();
            this.dtpExpiration = new DateTimePicker();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.grpSearch = new GroupBox();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.btnShowAll = new Button();
            this.btnExport = new Button();
            this.lblLegend = new Label();
            this.dgvItems = new DataGridView();
            this.grpDetails.SuspendLayout();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(380, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PantryPal - Grocery Stock Manager";
            //
            // lblWarning
            //
            this.lblWarning.AutoSize = true;
            this.lblWarning.ForeColor = Color.Red;
            this.lblWarning.Location = new Point(14, 44);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new Size(10, 15);
            this.lblWarning.TabIndex = 1;
            this.lblWarning.Text = "";
            //
            // grpDetails
            //
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblQuantity);
            this.grpDetails.Controls.Add(this.txtQuantity);
            this.grpDetails.Controls.Add(this.lblExpiration);
            this.grpDetails.Controls.Add(this.dtpExpiration);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);
            this.grpDetails.Location = new Point(12, 70);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new Size(380, 170);
            this.grpDetails.TabIndex = 2;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Item Details";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(15, 28);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(64, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Item Name:";
            //
            // txtName
            //
            this.txtName.Location = new Point(110, 25);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(250, 23);
            this.txtName.TabIndex = 1;
            //
            // lblQuantity
            //
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new Point(15, 62);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new Size(54, 15);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            //
            // txtQuantity
            //
            this.txtQuantity.Location = new Point(110, 59);
            this.txtQuantity.MaxLength = 4;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new Size(80, 23);
            this.txtQuantity.TabIndex = 3;
            //
            // lblExpiration
            //
            this.lblExpiration.AutoSize = true;
            this.lblExpiration.Location = new Point(15, 96);
            this.lblExpiration.Name = "lblExpiration";
            this.lblExpiration.Size = new Size(91, 15);
            this.lblExpiration.TabIndex = 4;
            this.lblExpiration.Text = "Expiration Date:";
            //
            // dtpExpiration
            //
            this.dtpExpiration.Format = DateTimePickerFormat.Short;
            this.dtpExpiration.Location = new Point(110, 92);
            this.dtpExpiration.MaxDate = new System.DateTime(2100, 12, 31);
            this.dtpExpiration.MinDate = new System.DateTime(2000, 1, 1);
            this.dtpExpiration.Name = "dtpExpiration";
            this.dtpExpiration.Size = new Size(120, 23);
            this.dtpExpiration.TabIndex = 5;
            //
            // btnAdd
            //
            this.btnAdd.Location = new Point(15, 128);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(75, 28);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new Point(97, 128);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new Size(75, 28);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new Point(179, 128);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(75, 28);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new Point(261, 128);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(75, 28);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // grpSearch
            //
            this.grpSearch.Controls.Add(this.lblSearch);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnShowAll);
            this.grpSearch.Controls.Add(this.btnExport);
            this.grpSearch.Controls.Add(this.lblLegend);
            this.grpSearch.Location = new Point(410, 70);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new Size(395, 170);
            this.grpSearch.TabIndex = 3;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search and Tools";
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new Point(15, 28);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new Size(64, 15);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Item Name:";
            //
            // txtSearch
            //
            this.txtSearch.Location = new Point(90, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(200, 23);
            this.txtSearch.TabIndex = 1;
            //
            // btnSearch
            //
            this.btnSearch.Location = new Point(298, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(80, 27);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnShowAll
            //
            this.btnShowAll.Location = new Point(90, 62);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new Size(100, 27);
            this.btnShowAll.TabIndex = 3;
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            //
            // btnExport
            //
            this.btnExport.Location = new Point(200, 62);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new Size(100, 27);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "Export to CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // lblLegend
            //
            this.lblLegend.AutoSize = true;
            this.lblLegend.Location = new Point(15, 115);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new Size(340, 30);
            this.lblLegend.TabIndex = 5;
            this.lblLegend.Text = "Red = Expired\r\nYellow = Nearly Expired (7 days or less)";
            //
            // dgvItems
            //
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new Point(12, 250);
            this.dgvItems.MultiSelect = false;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new Size(793, 258);
            this.dgvItems.TabIndex = 4;
            this.dgvItems.CellClick += new DataGridViewCellEventHandler(this.dgvItems_CellClick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(820, 520);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.lblTitle);
            this.MinimumSize = new Size(836, 559);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PantryPal";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
