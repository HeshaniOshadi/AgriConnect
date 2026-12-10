using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectOfficer.Models
{
    public class SupplyRequestReview
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int SupplyRequestId { get; set; }

        [Required]
        public int OfficerId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string Remarks { get; set; } = "";

        public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;

        public Officer? Officer { get; set; }
    }
}
