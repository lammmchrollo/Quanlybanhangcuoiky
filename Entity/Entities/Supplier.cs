using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Entity.Common;

namespace Entity.Entities
{
    [Table("Suppliers")]
    public class Supplier : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = "";

        [MaxLength(20)]
        public string Phone { get; set; } = "";

        [MaxLength(300)]
        public string Address { get; set; } = "";

        public bool IsActive { get; set; } = true;

        public List<Product> Products { get; set; } = new();
    }
}
