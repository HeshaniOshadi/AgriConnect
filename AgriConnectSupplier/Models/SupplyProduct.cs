using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectSupplier.Models
{
    public class SupplyProduct
    {                          
        [Key]
        public int SupplyProductId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required, MaxLength(100)]
        public string ProductName { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal StockQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public string Unit { get; set; } = "kg";

        public bool IsAvailable { get; set; } = true;

        public Supplier? Supplier { get; set; }
    }
}
