using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectFarmer.Models
{
    public class Farmer
    {
        [Key]
        public int FarmerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public string? PasswordHash { get; set; }

        public ICollection<SupplyRequest> SupplyRequests { get; set; }
            = new List<SupplyRequest>();

        public ICollection<CropListing> CropListings { get; set; }
            = new List<CropListing>();

        public ICollection<FarmerOrder> FarmerOrders { get; set; }
            = new List<FarmerOrder>();
    }
}
