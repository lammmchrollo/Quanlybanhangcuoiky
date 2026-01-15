using System;
using System.Collections.Generic;

namespace Entity.Requests
{
    public class PurchaseCreateRequest
    {
        public string ReceiptNo { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? SupplierId { get; set; }
        public string? Note { get; set; }
        public List<PurchaseLineRequest> Lines { get; set; } = new();
    }

    public class PurchaseLineRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
    }


}
