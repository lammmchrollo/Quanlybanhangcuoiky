namespace UI.Forms
{
    partial class ProductEditForm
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
            txtCode = new TextBox();
            txtName = new TextBox();
            txtUnit = new TextBox();
            nudPurchasePrice = new NumericUpDown();
            nudSalePrice = new NumericUpDown();
            nudStock = new NumericUpDown();
            nudReorder = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSalePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).BeginInit();
            SuspendLayout();
            // 
            // txtCode
            // 
            txtCode.Location = new Point(222, 66);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(150, 27);
            txtCode.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(222, 109);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 27);
            txtName.TabIndex = 1;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(222, 152);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(150, 27);
            txtUnit.TabIndex = 2;
            // 
            // nudPurchasePrice
            // 
            nudPurchasePrice.DecimalPlaces = 2;
            nudPurchasePrice.Location = new Point(222, 195);
            nudPurchasePrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudPurchasePrice.Name = "nudPurchasePrice";
            nudPurchasePrice.Size = new Size(150, 27);
            nudPurchasePrice.TabIndex = 3;
            // 
            // nudSalePrice
            // 
            nudSalePrice.DecimalPlaces = 2;
            nudSalePrice.Location = new Point(222, 243);
            nudSalePrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudSalePrice.Name = "nudSalePrice";
            nudSalePrice.Size = new Size(150, 27);
            nudSalePrice.TabIndex = 4;
            // 
            // nudStock
            // 
            nudStock.Location = new Point(222, 293);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(150, 27);
            nudStock.TabIndex = 5;
            // 
            // nudReorder
            // 
            nudReorder.Location = new Point(222, 341);
            nudReorder.Name = "nudReorder";
            nudReorder.Size = new Size(150, 27);
            nudReorder.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(71, 405);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "Lưu ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(245, 405);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 69);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 9;
            label1.Text = "Mã hàng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 111);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 10;
            label2.Text = "Tên hàng:  ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 161);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 11;
            label3.Text = "Đơn vị tính: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(71, 204);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 12;
            label4.Text = "Giá nhập:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(71, 247);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 13;
            label5.Text = "Giá bán: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(71, 297);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 14;
            label6.Text = "Tồn kho:  ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(71, 345);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 15;
            label7.Text = "Ngưỡng cảnh báo:";
            // 
            // ProductEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(493, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(nudReorder);
            Controls.Add(nudStock);
            Controls.Add(nudSalePrice);
            Controls.Add(nudPurchasePrice);
            Controls.Add(txtUnit);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Name = "ProductEditForm";
            Text = "ProductEditForm";
            ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSalePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReorder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCode;
        private TextBox txtName;
        private TextBox txtUnit;
        private NumericUpDown nudPurchasePrice;
        private NumericUpDown nudSalePrice;
        private NumericUpDown nudStock;
        private NumericUpDown nudReorder;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}