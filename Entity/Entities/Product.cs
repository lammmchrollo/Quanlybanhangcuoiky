using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("Products")]
    public class Product : BaseEntity
    {
        [Required, MaxLength(30)]
        public string Code { get; set; } = "";

        [Required, MaxLength(200)]
        public string Name { get; set; } = "";

        [MaxLength(50)]
        public string Unit { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalePrice { get; set; }

        public int StockQuantity { get; set; }

        public int ReorderLevel { get; set; }  // ngưỡng cảnh báo tồn kho thấp

        public bool IsActive { get; set; } = true;

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
