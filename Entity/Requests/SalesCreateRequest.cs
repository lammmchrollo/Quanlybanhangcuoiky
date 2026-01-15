using System;
using System.Collections.Generic;

namespace Entity.Requests
{
    public class SalesCreateRequest
    {
        public string InvoiceNo { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<SalesLineRequest> Lines { get; set; } = new();

        public string CustomerName { get; set; } = "";
    }

    public class SalesLineRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
    }

}
