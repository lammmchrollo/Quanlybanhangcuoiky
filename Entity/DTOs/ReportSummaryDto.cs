using System;

namespace Entity.DTOs
{
    public class ReportSummaryDto
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }

        public int PurchaseCount { get; set; }
        public int PurchaseLineCount { get; set; }
        public int PurchaseTotalQty { get; set; }
        public decimal PurchaseTotalAmount { get; set; }

        public int SalesCount { get; set; }
        public int SalesLineCount { get; set; }
        public int SalesTotalQty { get; set; }
        public decimal SalesTotalAmount { get; set; }

        // lợi nhuận gộp (ước tính): doanh thu - tiền vốn theo line (UnitPrice nhập/bán bạn đang lưu)
        public decimal GrossProfit { get; set; }
    }
}
