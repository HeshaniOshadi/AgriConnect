
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectFarmer.Models
{
    public class SupplyRequest
    {
        [Key]
        public int SupplyRequestId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string SupplyName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        // CONFIRMED SUPPLIER QUOTATION

        [Range(1, int.MaxValue)]
        public int? ConfirmedQuotationId { get; set; }

        // QUOTATION CONFIRMATION DATE

        public DateTime? ConfirmedAt { get; set; }

        // FARMER RELATIONSHIP

        [ForeignKey(nameof(FarmerId))]
        public Farmer? Farmer { get; set; }
    }
}
