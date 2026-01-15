namespace UI.Forms
{
    partial class MainForm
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
            btnProducts = new Button();
            btnPurchase = new Button();
            btnSales = new Button();
            btnReport = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(22, 147);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(407, 110);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Hàng Hóa";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnPurchase
            // 
            btnPurchase.Location = new Point(22, 281);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(407, 100);
            btnPurchase.TabIndex = 1;
            btnPurchase.Text = "Nhập hàng";
            btnPurchase.UseVisualStyleBackColor = true;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnSales
            // 
            btnSales.Location = new Point(437, 147);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(398, 110);
            btnSales.TabIndex = 2;
            btnSales.Text = "Bán hàng";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(446, 281);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(398, 100);
            btnReport.TabIndex = 3;
            btnReport.Text = "Báo cáo";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(323, 43);
            label1.Name = "label1";
            label1.Size = new Size(227, 35);
            label1.TabIndex = 4;
            label1.Text = "QUẢN LÝ TẠP HÓA";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 450);
            Controls.Add(label1);
            Controls.Add(btnReport);
            Controls.Add(btnSales);
            Controls.Add(btnPurchase);
            Controls.Add(btnProducts);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProducts;
        private Button btnPurchase;
        private Button btnSales;
        private Button btnReport;
        private Label label1;
    }
}