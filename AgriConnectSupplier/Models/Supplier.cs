using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectSupplier.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required, MaxLength(100)]
        public string SupplierName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = "";

        [MaxLength(100)]
        public string Region { get; set; } = "";

        public string Address { get; set; } = "";

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        // Stores a securely hashed password, never plain text.
        // Nullable to support existing supplier records.
        public string? PasswordHash { get; set; }
    }
}
