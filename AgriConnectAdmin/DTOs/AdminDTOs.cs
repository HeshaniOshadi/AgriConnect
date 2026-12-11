using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectAdmin.DTOs
{
    // ADMIN DTOs

    public class CreateAdminDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = "";
    }

    public class UpdateAdminDto : CreateAdminDto
    {
        public bool IsActive { get; set; } = true;
    }

    public class AdminResponseDto : CreateAdminDto
    {
        public int AdminId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }


    // ADMIN ACCOUNT CREATION DTO

    public class CreateAdminAccountDto : CreateAdminDto
    {
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }


    // ADMIN LOGIN DTO

    public class LoginAdminDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }


    // SYSTEM USER COMMON DTO

    public class SystemUserBaseDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [RegularExpression(
            "^(Admin|Farmer|Supplier|Officer)$",
            ErrorMessage =
                "Role must be Admin, Farmer, Supplier or Officer.")]
        public string Role { get; set; } = "Farmer";

        public int? ExternalUserId { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }
    }


    // CREATE SYSTEM USER DTO

    public class CreateSystemUserDto : SystemUserBaseDto
    {
        [MinLength(8)]
        public string? Password { get; set; }
    }


    // UPDATE SYSTEM USER DTO

    public class UpdateSystemUserDto : SystemUserBaseDto
    {
        public bool IsActive { get; set; } = true;
    }


    // SYSTEM USER RESPONSE DTO

    public class SystemUserResponseDto : SystemUserBaseDto
    {
        public int UserId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }


    // USER ACTIVITY LOG DTOs

    public class CreateUserActivityLogDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";
    }

    public class UserActivityLogResponseDto
        : CreateUserActivityLogDto
    {
        public int ActivityLogId { get; set; }

        public DateTime ActivityDate { get; set; }
    }


    // SYSTEM ANNOUNCEMENT DTOs

    public class CreateSystemAnnouncementDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue)]
        public int AdminId { get; set; }
    }

    public class UpdateSystemAnnouncementDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = "";

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = "";

        public bool IsPublished { get; set; }
    }

    public class SystemAnnouncementResponseDto
        : CreateSystemAnnouncementDto
    {
        public int AnnouncementId { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsPublished { get; set; }
    }
}