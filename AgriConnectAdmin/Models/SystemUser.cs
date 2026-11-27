using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectAdmin.Models
{
    public class SystemUser
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "Farmer";

        public int? ExternalUserId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
