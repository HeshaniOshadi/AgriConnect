
using System.ComponentModel.DataAnnotations;

namespace AgriConnectSupplier.Models
{
    public class SupplierOrder
    {
        [Key]
        public int SupplierOrderId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int QuotationId { get; set; }

        // Farmer who confirmed the quotation
        [Range(1, int.MaxValue)]
        public int? FarmerId { get; set; }

        // Original farmer supply request
        [Range(1, int.MaxValue)]
        public int? SupplyRequestId { get; set; }

        [Required]
        [MaxLength(30)]
        public string DeliveryStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public DateTime? DeliveredAt { get; set; }

        // Navigation properties

        public Supplier? Supplier { get; set; }

        public SupplierQuotation? Quotation { get; set; }
    }
}
