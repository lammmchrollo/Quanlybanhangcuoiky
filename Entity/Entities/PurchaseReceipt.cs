using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("PurchaseReceipts")]
    public class PurchaseReceipt : BaseEntity
    {
        [Required, MaxLength(30)]
        public string ReceiptNo { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public List<PurchaseReceiptLine> Lines { get; set; } = new();

        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }

    }
}
