using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("PurchaseReceiptLines")]
    public class PurchaseReceiptLine : BaseEntity
    {
        public int PurchaseReceiptId { get; set; }
        public PurchaseReceipt PurchaseReceipt { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public decimal DiscountPercent { get; set; }  // 0..100
        public decimal LineTotal { get; set; }

    }
}
