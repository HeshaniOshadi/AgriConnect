using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectAdmin.Models
{
    public class SystemAnnouncement
    {
        [Key]
        public int AnnouncementId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = "";

        [Required]
        public int AdminId { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public bool IsPublished { get; set; } = false;

        public Admin? Admin { get; set; }
    }
}
