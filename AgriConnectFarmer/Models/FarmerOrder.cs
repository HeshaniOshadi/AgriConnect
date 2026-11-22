
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectFarmer.Models
{
    public class FarmerOrder
    {
        [Key]
        public int FarmerOrderId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        public int CropListingId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(FarmerId))]
        public Farmer? Farmer { get; set; }

        [ForeignKey(nameof(CropListingId))]
        public CropListing? CropListing { get; set; }
    }
}
