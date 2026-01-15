using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL.Interfaces;
using ClosedXML.Excel;
using Entity.DTOs;


namespace UI.Forms
{
    public partial class ReportForm : Form
    {
        private readonly IReportService _reportService;

        public ReportForm(IReportService reportService)
        {
            InitializeComponent();

            cboMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;

            // Month 1..12
            for (int m = 1; m <= 12; m++) cboMonth.Items.Add(m);

            // Year: lấy quanh năm hiện tại cho tiện demo
            int currentYear = DateTime.Now.Year;
            for (int y = currentYear - 5; y <= currentYear + 1; y++) cboYear.Items.Add(y);

            cboMonth.SelectedItem = DateTime.Now.Month;
            cboYear.SelectedItem = DateTime.Now.Year;

            _reportService = reportService;

            dgvDaily.AutoGenerateColumns = true;
            dgvTopProducts.AutoGenerateColumns = true;

            dtpFrom.Value = DateTime.Now.Date.AddDays(-7);
            dtpTo.Value = DateTime.Now.Date;
        }

        private async void btnView_Click(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                var from = dtpFrom.Value.Date;
                var to = dtpTo.Value.Date;

                var total = await _reportService.GetTotalRevenueAsync(from, to);
                lblTotalRevenue.Text = $"Tổng doanh thu: {total:n0}";

                var daily = await _reportService.GetDailyRevenueAsync(from, to);
                dgvDaily.DataSource = daily;

                var top = await _reportService.GetTopProductsAsync(from, to, 10);
                dgvTopProducts.DataSource = top;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnViewMonth_Click(object sender, EventArgs e)
        {
            await LoadMonthlyReportAsync();
        }

        private async Task LoadMonthlyReportAsync()
        {
            try
            {
                if (cboMonth.SelectedItem == null || cboYear.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn tháng và năm.");
                    return;
                }

                int month = (int)cboMonth.SelectedItem;
                int year = (int)cboYear.SelectedItem;

                var total = await _reportService.GetMonthlyTotalRevenueAsync(year, month);
                lblTotalRevenue.Text = $"Tổng doanh thu tháng {month}/{year}: {total:n0}";

                var daily = await _reportService.GetDailyRevenueOfMonthAsync(year, month);
                dgvDaily.DataSource = daily;

                // Nếu bạn muốn Top SP theo tháng:
                var from = new DateTime(year, month, 1);
                var to = from.AddMonths(1).AddDays(-1); // inclusive display
                dgvTopProducts.DataSource = await _reportService.GetTopProductsAsync(from, to, 10);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "CSV (*.csv)|*.csv",
                    FileName = "BaoCaoDoanhThu.csv"
                };

                if (sfd.ShowDialog() != DialogResult.OK) return;

                ExportDataGridViewToCsv(dgvDaily, sfd.FileName);
                MessageBox.Show("Xuất CSV thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private static void ExportDataGridViewToCsv(DataGridView dgv, string filePath)
        {
            using var sw = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8);

            // Header
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sw.Write(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1) sw.Write(",");
            }
            sw.WriteLine();

            // Rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    var val = row.Cells[i].Value?.ToString() ?? "";
                    val = val.Replace("\"", "\"\""); // escape quotes
                    sw.Write($"\"{val}\"");
                    if (i < dgv.Columns.Count - 1) sw.Write(",");
                }
                sw.WriteLine();
            }
        }

        private async void btnExportExcelFull_Click(object sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "Excel (*.xlsx)|*.xlsx",
                    FileName = "BaoCaoChiTiet.xlsx"
                };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var from = dtpFrom.Value.Date;
                var to = dtpTo.Value.Date;

                var summary = await _reportService.GetSummaryAsync(from, to);
                var productInOut = await _reportService.GetProductInOutAsync(from, to);
                var purchaseLines = await _reportService.GetPurchaseLinesAsync(from, to);
                var salesLines = await _reportService.GetSalesLinesAsync(from, to);

                ExportFullExcel(sfd.FileName, summary, productInOut, purchaseLines, salesLines);

                MessageBox.Show("Xuất Excel đầy đủ thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private static void ExportFullExcel(
    string path,
    Entity.DTOs.ReportSummaryDto summary,
    List<Entity.DTOs.ProductInOutDto> productInOut,
    List<Entity.DTOs.PurchaseLineDto> purchaseLines,
    List<Entity.DTOs.SalesLineDto> salesLines)
        {
            using var wb = new XLWorkbook();

            // 1) Summary sheet
            var ws1 = wb.Worksheets.Add("Summary");
            ws1.Cell(1, 1).Value = "Từ ngày"; ws1.Cell(1, 2).Value = summary.From.ToString("dd/MM/yyyy");
            ws1.Cell(2, 1).Value = "Đến ngày"; ws1.Cell(2, 2).Value = summary.To.ToString("dd/MM/yyyy");

            ws1.Cell(4, 1).Value = "Tổng nhập"; ws1.Cell(4, 2).Value = summary.PurchaseTotalAmount;
            ws1.Cell(5, 1).Value = "Tổng bán"; ws1.Cell(5, 2).Value = summary.SalesTotalAmount;
            ws1.Cell(6, 1).Value = "Lợi nhuận gộp"; ws1.Cell(6, 2).Value = summary.GrossProfit;

            ws1.Cell(8, 1).Value = "Số phiếu nhập"; ws1.Cell(8, 2).Value = summary.PurchaseCount;
            ws1.Cell(9, 1).Value = "Số dòng nhập"; ws1.Cell(9, 2).Value = summary.PurchaseLineCount;
            ws1.Cell(10, 1).Value = "Tổng SL nhập"; ws1.Cell(10, 2).Value = summary.PurchaseTotalQty;

            ws1.Cell(12, 1).Value = "Số hóa đơn bán"; ws1.Cell(12, 2).Value = summary.SalesCount;
            ws1.Cell(13, 1).Value = "Số dòng bán"; ws1.Cell(13, 2).Value = summary.SalesLineCount;
            ws1.Cell(14, 1).Value = "Tổng SL bán"; ws1.Cell(14, 2).Value = summary.SalesTotalQty;

            ws1.Columns().AdjustToContents();

            // 2) ProductInOut
            var ws2 = wb.Worksheets.Add("ProductInOut");
            ws2.Cell(1, 1).InsertTable(productInOut);
            ws2.Columns().AdjustToContents();

            // 3) PurchaseLines
            var ws3 = wb.Worksheets.Add("PurchaseLines");
            ws3.Cell(1, 1).InsertTable(purchaseLines);
            ws3.Columns().AdjustToContents();

            // 4) SalesLines
            var ws4 = wb.Worksheets.Add("SalesLines");
            ws4.Cell(1, 1).InsertTable(salesLines);
            ws4.Columns().AdjustToContents();

            wb.SaveAs(path);
        }


    }
}
