using System;

namespace Entity.DTOs
{
    public class SalesHeaderDto
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; } = "";
    }
}
