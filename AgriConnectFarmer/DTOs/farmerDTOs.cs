
using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectFarmer.DTOs
{
    // FARMER DTOs

    public class CreateFarmerDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }

    public class FarmerLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateFarmerDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;
    }

    public class FarmerResponseDto
    {
        public int FarmerId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime RegisteredAt { get; set; }
    }

    // CROP LISTING DTOs

    public class CreateCropListingDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CropName { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PricePerUnit { get; set; }

        [Required]
        public string Unit { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }

    public class UpdateCropListingDto
    {
        [Required]
        public string CropName { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PricePerUnit { get; set; }

        [Required]
        public string Unit { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }
    }

    public class CropListingResponseDto
    {
        public int CropListingId { get; set; }

        public int FarmerId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal PricePerUnit { get; set; }

        public string Unit { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    // SUPPLY REQUEST DTOs

    public class CreateSupplyRequestDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string SupplyName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateSupplyRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string SupplyName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }

    // OFFICER APPROVAL DTO

    public class UpdateSupplyRequestStatusDto
    {
        [Required]
        [RegularExpression(
            "^(Approved|Rejected)$",
            ErrorMessage = "Status must be Approved or Rejected.")]
        public string Status { get; set; } = string.Empty;
    }

    // SUPPLY REQUEST RESPONSE

    public class SupplyRequestResponseDto
    {
        public int SupplyRequestId { get; set; }

        public int FarmerId { get; set; }

        public string SupplyName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime RequestedAt { get; set; }

        public int? ConfirmedQuotationId { get; set; }

        public DateTime? ConfirmedAt { get; set; }
    }

    // FARMER QUOTATION CONFIRMATION DTO

    public class ConfirmQuotationDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }
    }

    // SUPPLIER ORDER API RESPONSE DTO

    public class SupplierOrderResponseDto
    {
        public int SupplierOrderId { get; set; }

        public int SupplierId { get; set; }

        public int QuotationId { get; set; }

        public int? FarmerId { get; set; }

        public int? SupplyRequestId { get; set; }

        public string DeliveryStatus { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public DateTime? DeliveredAt { get; set; }
    }

    // SUPPLY REQUEST SYNCHRONIZATION RESPONSE

    public class SupplyRequestSynchronizationResponseDto
    {
        public int SupplyRequestId { get; set; }

        public int SupplierOrderId { get; set; }

        public int QuotationId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string DeliveryStatus { get; set; } = string.Empty;

        public DateTime? ConfirmedAt { get; set; }

        public DateTime? DeliveredAt { get; set; }
    }

    // FARMER ORDER DTOs

    public class CreateFarmerOrderDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int CropListingId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }
    }

    public class UpdateFarmerOrderDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }
    }

    public class UpdateFarmerOrderStatusDto
{
    [Required]
    [RegularExpression(
        "^(Confirmed|Completed|Cancelled)$",
        ErrorMessage = "Status must be Confirmed, Completed or Cancelled.")]
    public string Status { get; set; } = string.Empty;
}

    public class FarmerOrderResponseDto
    {
        public int FarmerOrderId { get; set; }

        public int FarmerId { get; set; }

        public int CropListingId { get; set; }

        public decimal Quantity { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime OrderDate { get; set; }
    }
}
