using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectSupplier.DTOs
{
    // SUPPLIER CRUD DTOs

    public class CreateSupplierDto
    {
        [Required]
        public string SupplierName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";
        public string Region { get; set; } = "";
        public string Address { get; set; } = "";
    }

    // SUPPLIER REGISTRATION

    public class RegisterSupplierDto : CreateSupplierDto
    {
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }

    // SUPPLIER LOGIN

    public class LoginSupplierDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }

    public class UpdateSupplierDto : CreateSupplierDto
    {
    }

    public class SupplierResponseDto : CreateSupplierDto
    {
        public int SupplierId { get; set; }

        public DateTime RegisteredAt { get; set; }
    }

    // SUPPLY PRODUCT DTOs

    public class CreateSupplyProductDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Required]
        public string ProductName { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal StockQuantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public string Unit { get; set; } = "kg";

        public bool IsAvailable { get; set; } = true;
    }

    public class UpdateSupplyProductDto
    {
        [Required]
        public string ProductName { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal StockQuantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public string Unit { get; set; } = "kg";

        public bool IsAvailable { get; set; } = true;
    }

    public class SupplyProductResponseDto
        : CreateSupplyProductDto
    {
        public int SupplyProductId { get; set; }
    }

    // SUPPLIER QUOTATION DTOs

    public class CreateSupplierQuotationDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyProductId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal AvailableQuantity { get; set; }

        [Required]
        public DateTime EstimatedDeliveryDate { get; set; }
    }

    public class UpdateSupplierQuotationDto
    {
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal AvailableQuantity { get; set; }

        [Required]
        public DateTime EstimatedDeliveryDate { get; set; }
    }

    // UPDATE QUOTATION STATUS - OFFICER APPROVAL

    public class UpdateSupplierQuotationStatusDto
    {
        [Required]
        [RegularExpression(
            "^(Approved|Rejected)$",
            ErrorMessage = "Status must be Approved or Rejected.")]
        public string Status { get; set; } = "";
    }

    // QUOTATION RESPONSE

    public class SupplierQuotationResponseDto
    {
        public int QuotationId { get; set; }

        public int SupplierId { get; set; }

        public int SupplyRequestId { get; set; }

        public int? SupplyProductId { get; set; }

        public decimal Price { get; set; }

        public decimal AvailableQuantity { get; set; }

        public DateTime EstimatedDeliveryDate { get; set; }

        public string Status { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }

    // EXISTING SUPPLIER ORDER DTO

    public class CreateSupplierOrderDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }
    }

    // FARMER QUOTATION CONFIRMATION

    public class ConfirmQuotationDto
    {
        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }
    }

    // FARMER API SUPPLY REQUEST RESPONSE

    public class FarmerSupplyRequestResponseDto
    {
        public int SupplyRequestId { get; set; }

        public int FarmerId { get; set; }

        public string SupplyName { get; set; } = "";

        public int Quantity { get; set; }

        public string Description { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime RequestedAt { get; set; }
    }

    // UPDATE SUPPLIER ORDER DELIVERY STATUS

    public class UpdateSupplierOrderDto
    {
        [Required]
        [RegularExpression(
            "^(Processing|Shipped|Delivered)$",
            ErrorMessage = "Invalid delivery status.")]
        public string DeliveryStatus { get; set; } = "";
    }

    // SUPPLIER ORDER RESPONSE

    public class SupplierOrderResponseDto
    {
        public int SupplierOrderId { get; set; }

        public int SupplierId { get; set; }

        public int QuotationId { get; set; }

        public int? FarmerId { get; set; }

        public int? SupplyRequestId { get; set; }

        public string DeliveryStatus { get; set; } = "";

        public DateTime OrderDate { get; set; }

        public DateTime? DeliveredAt { get; set; }
    }
}
