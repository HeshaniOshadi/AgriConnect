using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AgriConnectAdmin.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = "";

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        [JsonIgnore]
        public string? PasswordHash { get; set; }
    }
}
