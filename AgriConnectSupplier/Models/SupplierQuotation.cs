using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectSupplier.Models
{
    public class SupplierQuotation
    {
        [Key]
        public int QuotationId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int SupplyRequestId { get; set; }

        public int? SupplyProductId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal AvailableQuantity { get; set; }

        [Required]
        public DateTime EstimatedDeliveryDate { get; set; }

        public string Status { get; set; } = "PendingReview";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Supplier? Supplier { get; set; }

        public SupplyProduct? SupplyProduct { get; set; }
    }
}
