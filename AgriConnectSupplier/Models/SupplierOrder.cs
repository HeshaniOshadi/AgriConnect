using System.ComponentModel.DataAnnotations;

namespace AgriConnectSupplier.Models
{
    public class SupplierOrder
    {
        [Key]
        public int SupplierOrderId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        // External reference to approved quotation
        [Required]
        public int QuotationId { get; set; }

        public string DeliveryStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public DateTime? DeliveredAt { get; set; }

        public Supplier? Supplier { get; set; }
    }
}
