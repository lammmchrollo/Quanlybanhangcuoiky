namespace UI.Forms
{
    partial class ReportForm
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
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnView = new Button();
            lblTotalRevenue = new Label();
            dgvDaily = new DataGridView();
            dgvTopProducts = new DataGridView();
            cboMonth = new ComboBox();
            cboYear = new ComboBox();
            btnViewMonth = new Button();
            btnExportCsv = new Button();
            btnExportExcelFull = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDaily).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            SuspendLayout();
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(293, 28);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(250, 27);
            dtpFrom.TabIndex = 0;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(657, 28);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(250, 27);
            dtpTo.TabIndex = 1;
            // 
            // btnView
            // 
            btnView.Location = new Point(431, 128);
            btnView.Name = "btnView";
            btnView.Size = new Size(154, 29);
            btnView.TabIndex = 2;
            btnView.Text = "Xem báo cáo";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(32, 523);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(164, 20);
            lblTotalRevenue.TabIndex = 3;
            lblTotalRevenue.Text = "hiển thị tổng doanh thu";
            // 
            // dgvDaily
            // 
            dgvDaily.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDaily.Location = new Point(32, 193);
            dgvDaily.Name = "dgvDaily";
            dgvDaily.RowHeadersWidth = 51;
            dgvDaily.Size = new Size(553, 310);
            dgvDaily.TabIndex = 4;
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopProducts.Location = new Point(602, 193);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.RowHeadersWidth = 51;
            dgvTopProducts.Size = new Size(599, 310);
            dgvTopProducts.TabIndex = 5;
            // 
            // cboMonth
            // 
            cboMonth.FormattingEnabled = true;
            cboMonth.Location = new Point(392, 61);
            cboMonth.Name = "cboMonth";
            cboMonth.Size = new Size(151, 28);
            cboMonth.TabIndex = 6;
            // 
            // cboYear
            // 
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(657, 63);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(151, 28);
            cboYear.TabIndex = 7;
            // 
            // btnViewMonth
            // 
            btnViewMonth.Location = new Point(602, 128);
            btnViewMonth.Name = "btnViewMonth";
            btnViewMonth.Size = new Size(152, 29);
            btnViewMonth.TabIndex = 8;
            btnViewMonth.Text = "Xem theo tháng";
            btnViewMonth.UseVisualStyleBackColor = true;
            btnViewMonth.Click += btnViewMonth_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(453, 523);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(132, 29);
            btnExportCsv.TabIndex = 9;
            btnExportCsv.Text = "Xuất báo cáo";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // btnExportExcelFull
            // 
            btnExportExcelFull.Location = new Point(602, 523);
            btnExportExcelFull.Name = "btnExportExcelFull";
            btnExportExcelFull.Size = new Size(164, 29);
            btnExportExcelFull.TabIndex = 13;
            btnExportExcelFull.Text = "Báo cáo toàn bộ";
            btnExportExcelFull.UseVisualStyleBackColor = true;
            btnExportExcelFull.Click += btnExportExcelFull_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1254, 630);
            Controls.Add(btnExportExcelFull);
            Controls.Add(btnExportCsv);
            Controls.Add(btnViewMonth);
            Controls.Add(cboYear);
            Controls.Add(cboMonth);
            Controls.Add(dgvTopProducts);
            Controls.Add(dgvDaily);
            Controls.Add(lblTotalRevenue);
            Controls.Add(btnView);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Name = "ReportForm";
            Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)dgvDaily).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnView;
        private Label lblTotalRevenue;
        private DataGridView dgvDaily;
        private DataGridView dgvTopProducts;
        private ComboBox cboMonth;
        private ComboBox cboYear;
        private Button btnViewMonth;
        private Button btnExportCsv;
        private Button btnExportExcelFull;
    }
}