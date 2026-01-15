using System;

namespace Entity.DTOs
{
    public class PurchaseLineDto
    {
        public string ReceiptNo { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public int ProductId { get; set; }
        public string ProductCode { get; set; } = "";
        public string ProductName { get; set; } = "";

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal LineTotal { get; set; }
    }
}
