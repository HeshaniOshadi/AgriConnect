
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectFarmer.Models
{
    public class CropListing
    {
        [Key]
        public int CropListingId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CropName { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerUnit { get; set; }

        [MaxLength(20)]
        public string Unit { get; set; } = "kg";

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(FarmerId))]
        public Farmer? Farmer { get; set; }
    }
}
