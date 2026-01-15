namespace UI.Forms
{
    partial class PurchaseForm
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
            txtReceiptNo = new TextBox();
            dtpCreatedAt = new DateTimePicker();
            dgvLines = new DataGridView();
            btnSave = new Button();
            btnAddRow = new Button();
            btnRemoveRow = new Button();
            label1 = new Label();
            label2 = new Label();
            lblTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
            SuspendLayout();
            // 
            // txtReceiptNo
            // 
            txtReceiptNo.Location = new Point(123, 84);
            txtReceiptNo.Name = "txtReceiptNo";
            txtReceiptNo.Size = new Size(189, 27);
            txtReceiptNo.TabIndex = 0;
            // 
            // dtpCreatedAt
            // 
            dtpCreatedAt.Location = new Point(366, 84);
            dtpCreatedAt.Name = "dtpCreatedAt";
            dtpCreatedAt.Size = new Size(250, 27);
            dtpCreatedAt.TabIndex = 1;
            // 
            // dgvLines
            // 
            dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLines.Location = new Point(123, 136);
            dgvLines.Name = "dgvLines";
            dgvLines.RowHeadersWidth = 51;
            dgvLines.Size = new Size(493, 198);
            dgvLines.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(138, 354);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 3;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(282, 354);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(133, 29);
            btnAddRow.TabIndex = 4;
            btnAddRow.Text = "Thêm Dòng";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(453, 354);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(133, 29);
            btnRemoveRow.TabIndex = 5;
            btnRemoveRow.Text = "Xóa Dòng";
            btnRemoveRow.UseVisualStyleBackColor = true;
            btnRemoveRow.Click += btnRemoveRow_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(123, 51);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 6;
            label1.Text = "Mã Phiếu Nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(366, 51);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 7;
            label2.Text = "Ngày Nhập";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(639, 199);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(91, 20);
            lblTotalAmount.TabIndex = 8;
            lblTotalAmount.Text = "Tổng tiền: 0 ";
            // 
            // PurchaseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotalAmount);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRemoveRow);
            Controls.Add(btnAddRow);
            Controls.Add(btnSave);
            Controls.Add(dgvLines);
            Controls.Add(dtpCreatedAt);
            Controls.Add(txtReceiptNo);
            Name = "PurchaseForm";
            Text = "PurchaseForm";
            Load += PurchaseForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtReceiptNo;
        private DateTimePicker dtpCreatedAt;
        private DataGridView dgvLines;
        private Button btnSave;
        private Button btnAddRow;
        private Button btnRemoveRow;
        private Label label1;
        private Label label2;
        private Label lblTotalAmount;
    }
}