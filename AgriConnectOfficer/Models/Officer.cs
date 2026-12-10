using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AgriConnectOfficer.Models
{
    public class Officer
    {
        [Key]
        public int OfficerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = "";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public string? PasswordHash { get; set; }
    }
}
