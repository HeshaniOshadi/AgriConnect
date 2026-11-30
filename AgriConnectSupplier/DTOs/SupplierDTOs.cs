using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnectSupplier.DTOs
{
    // Supplier CRUD DTOs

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

    // Used for supplier registration with a password
    public class RegisterSupplierDto : CreateSupplierDto
    {
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }

    // Used for supplier login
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

    // Supply Product DTOs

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

    public class SupplyProductResponseDto : CreateSupplyProductDto
    {
        public int SupplyProductId { get; set; }
    }

    // Supplier Quotation DTOs

    public class CreateSupplierQuotationDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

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

    public class SupplierQuotationResponseDto
        : CreateSupplierQuotationDto
    {
        public int QuotationId { get; set; }
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }

    // Supplier Order DTOs

    public class CreateSupplierOrderDto
    {
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }
    }

    public class UpdateSupplierOrderDto
    {
        [Required]
        public string DeliveryStatus { get; set; } = "";
    }

    public class SupplierOrderResponseDto
    {
        public int SupplierOrderId { get; set; }
        public int SupplierId { get; set; }
        public int QuotationId { get; set; }
        public string DeliveryStatus { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }
}
