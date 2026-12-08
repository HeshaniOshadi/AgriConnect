using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectOfficer.Models
{
    public class OfficerActivityLog
    {
        [Key]
        public int ActivityLogId { get; set; }

        [Required]
        public int OfficerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";

        public DateTime ActivityDate { get; set; } = DateTime.UtcNow;

        public Officer? Officer { get; set; }
    }
}
