using System;

namespace Entity.DTOs
{
    public class PurchaseHeaderDto
    {
        public int Id { get; set; }
        public string ReceiptNo { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
    }
}
