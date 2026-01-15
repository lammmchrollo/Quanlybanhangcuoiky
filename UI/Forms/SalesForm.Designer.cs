namespace UI.Forms
{
    partial class SalesForm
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
            label1 = new Label();
            txtInvoiceNo = new TextBox();
            dtpCreatedAt = new DateTimePicker();
            label2 = new Label();
            dgvLines = new DataGridView();
            btnAddRow = new Button();
            btnRemoveRow = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 54);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã hóa đơn";
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Location = new Point(81, 77);
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(173, 27);
            txtInvoiceNo.TabIndex = 1;
            // 
            // dtpCreatedAt
            // 
            dtpCreatedAt.Location = new Point(349, 77);
            dtpCreatedAt.Name = "dtpCreatedAt";
            dtpCreatedAt.Size = new Size(298, 27);
            dtpCreatedAt.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(349, 54);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 3;
            label2.Text = "Ngày bán";
            // 
            // dgvLines
            // 
            dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLines.Location = new Point(81, 129);
            dgvLines.Name = "dgvLines";
            dgvLines.RowHeadersWidth = 51;
            dgvLines.Size = new Size(370, 290);
            dgvLines.TabIndex = 4;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(481, 127);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(166, 68);
            btnAddRow.TabIndex = 5;
            btnAddRow.Text = "Thêm dòng";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(481, 203);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(166, 68);
            btnRemoveRow.TabIndex = 6;
            btnRemoveRow.Text = "Xóa dòng";
            btnRemoveRow.UseVisualStyleBackColor = true;
            btnRemoveRow.Click += btnRemoveRow_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(481, 277);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(166, 68);
            btnSave.TabIndex = 7;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(481, 351);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(166, 68);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(81, 421);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(87, 20);
            lblTotalAmount.TabIndex = 9;
            lblTotalAmount.Text = "Tổng tiền: 0";
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotalAmount);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnRemoveRow);
            Controls.Add(btnAddRow);
            Controls.Add(dgvLines);
            Controls.Add(label2);
            Controls.Add(dtpCreatedAt);
            Controls.Add(txtInvoiceNo);
            Controls.Add(label1);
            Name = "SalesForm";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtInvoiceNo;
        private DateTimePicker dtpCreatedAt;
        private Label label2;
        private DataGridView dgvLines;
        private Button btnAddRow;
        private Button btnRemoveRow;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTotalAmount;
    }
}