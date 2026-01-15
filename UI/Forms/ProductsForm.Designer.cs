namespace UI.Forms
{
    partial class ProductsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnReload = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnLowStock = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(50, 104);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(658, 206);
            dgvProducts.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(50, 43);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(321, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(377, 31);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(153, 55);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(536, 31);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(183, 55);
            btnReload.TabIndex = 3;
            btnReload.Text = "Tải lại";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(736, 104);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(183, 55);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(737, 180);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(183, 55);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(737, 255);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(183, 55);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLowStock
            // 
            btnLowStock.Location = new Point(737, 31);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Size = new Size(182, 55);
            btnLowStock.TabIndex = 7;
            btnLowStock.Text = "Tồn kho thấp";
            btnLowStock.UseVisualStyleBackColor = true;
            btnLowStock.Click += btnLowStock_Click;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(956, 450);
            Controls.Add(btnLowStock);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(btnReload);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvProducts);
            Name = "ProductsForm";
            Text = "ProductsForm";
            Load += ProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnReload;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnLowStock;
    }
}