using System;
using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("StockMovements")]
    public class StockMovement : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // + nhập, - xuất
        public int QuantityChange { get; set; }

        // "IN" hoặc "OUT"
        public string MovementType { get; set; } = "";

        // tham chiếu phiếu nhập / hóa đơn
        public string RefNo { get; set; } = "";

        public string? Note { get; set; }
    }
}
