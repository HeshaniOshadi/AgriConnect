using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectOfficer.DTOs
{
    // OFFICER DTOs

    public class CreateOfficerDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = "";

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = "";

        [Required, MaxLength(100)]
        public string Department { get; set; } = "";
    }

    public class UpdateOfficerDto : CreateOfficerDto
    {
        public bool IsActive { get; set; } = true;
    }

    public class OfficerResponseDto : CreateOfficerDto
    {
        public int OfficerId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }


    // OFFICER AUTHENTICATION DTOs

    public class LoginOfficerDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }

    public class CreateOfficerAccountDto : CreateOfficerDto
    {
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }


    // SUPPLY REQUEST REVIEW DTOs

    public class CreateSupplyRequestReviewDto
    {
        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Range(1, int.MaxValue)]
        public int OfficerId { get; set; }

        [Required]
        [RegularExpression("^(Pending|Approved|Rejected)$")]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string Remarks { get; set; } = "";
    }

    public class UpdateSupplyRequestReviewDto
    {
        [Required]
        [RegularExpression("^(Pending|Approved|Rejected)$")]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string Remarks { get; set; } = "";
    }

    public class SupplyRequestReviewResponseDto
        : CreateSupplyRequestReviewDto
    {
        public int ReviewId { get; set; }

        public DateTime ReviewedAt { get; set; }
    }


    // QUOTATION REVIEW DTOs

    public class CreateQuotationReviewDto
    {
        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }

        [Range(1, int.MaxValue)]
        public int OfficerId { get; set; }

        [Required]
        [RegularExpression("^(Pending|Approved|Rejected)$")]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string Remarks { get; set; } = "";
    }

    public class UpdateQuotationReviewDto
    {
        [Required]
        [RegularExpression("^(Pending|Approved|Rejected)$")]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string Remarks { get; set; } = "";
    }

    public class QuotationReviewResponseDto
        : CreateQuotationReviewDto
    {
        public int QuotationReviewId { get; set; }

        public DateTime ReviewedAt { get; set; }
    }


    // OFFICER ACTIVITY LOG DTOs

    public class CreateOfficerActivityLogDto
    {
        [Range(1, int.MaxValue)]
        public int OfficerId { get; set; }

        [Required, MaxLength(100)]
        public string Action { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";
    }

    public class OfficerActivityLogResponseDto
        : CreateOfficerActivityLogDto
    {
        public int ActivityLogId { get; set; }

        public DateTime ActivityDate { get; set; }
    }
}
