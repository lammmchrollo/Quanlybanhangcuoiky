using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("SalesInvoices")]
    public class SalesInvoice : BaseEntity
    {
        [Required, MaxLength(30)]
        public string InvoiceNo { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<SalesInvoiceLine> Lines { get; set; } = new();

        public string CustomerName { get; set; } = "";
        public decimal TotalAmount { get; set; }

    }
}
