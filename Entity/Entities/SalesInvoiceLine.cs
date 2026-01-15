using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("SalesInvoiceLines")]
    public class SalesInvoiceLine : BaseEntity
    {
        public int SalesInvoiceId { get; set; }
        public SalesInvoice SalesInvoice { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }  // giá bán tại thời điểm bán

        public decimal DiscountPercent { get; set; }
        public decimal LineTotal { get; set; }

    }
}
