using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectAdmin.Models
{
    public class UserActivityLog
    {
        [Key]
        public int ActivityLogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";

        public DateTime ActivityDate { get; set; }
            = DateTime.UtcNow;

        public SystemUser? User { get; set; }
    }
}
