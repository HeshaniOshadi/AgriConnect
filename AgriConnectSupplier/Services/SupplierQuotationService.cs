using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectSupplier.Services
{
    public class SupplierQuotationService : ISupplierQuotationService
    {
        private readonly SupplierDbContext _db;

        public SupplierQuotationService(SupplierDbContext db)
        {
            _db = db;
        }

        private static SupplierQuotationResponseDto Map(
            SupplierQuotation q) => new()
        {
            QuotationId = q.QuotationId,
            SupplierId = q.SupplierId,
            SupplyRequestId = q.SupplyRequestId,
            Price = q.Price,
            AvailableQuantity = q.AvailableQuantity,
            EstimatedDeliveryDate = q.EstimatedDeliveryDate,
            Status = q.Status,
            CreatedAt = q.CreatedAt
        };

        public async Task<IEnumerable<SupplierQuotationResponseDto>> GetAllAsync()
        {
            var quotations = await _db.SupplierQuotations
                .AsNoTracking()
                .ToListAsync();

            return quotations.Select(Map);
        }

        public async Task<SupplierQuotationResponseDto?> GetByIdAsync(int id)
        {
            var quotation = await _db.SupplierQuotations.FindAsync(id);

            return quotation == null ? null : Map(quotation);
        }

        public async Task<SupplierQuotationResponseDto> CreateAsync(
            CreateSupplierQuotationDto dto)
        {
            // Validate Supplier
            if (!await _db.Suppliers.AnyAsync(
                s => s.SupplierId == dto.SupplierId))
            {
                throw new ArgumentException("Supplier not found.");
            }

            // Debug received date
            Console.WriteLine("========== QUOTATION DEBUG ==========");
            Console.WriteLine(
                $"Received delivery date: {dto.EstimatedDeliveryDate:O}"
            );
            Console.WriteLine(
                $"Received date kind: {dto.EstimatedDeliveryDate.Kind}"
            );
            Console.WriteLine(
                $"Current UTC date: {DateTime.UtcNow:O}"
            );
            Console.WriteLine("=====================================");

            // Validate future delivery date
            if (dto.EstimatedDeliveryDate <= DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "Estimated delivery must be in the future."
                );
            }

            // TODO: Validate SupplyRequestId through Farmer API.
            // TODO: Check regional eligibility and stock.

            var quotation = new SupplierQuotation
            {
                SupplierId = dto.SupplierId,
                SupplyRequestId = dto.SupplyRequestId,
                Price = dto.Price,
                AvailableQuantity = dto.AvailableQuantity,
                EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
                Status = "PendingReview"
            };

            _db.SupplierQuotations.Add(quotation);

            await _db.SaveChangesAsync();

            Console.WriteLine(
                "Quotation successfully saved to the database."
            );

            return Map(quotation);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplierQuotationDto dto)
        {
            var quotation = await _db.SupplierQuotations.FindAsync(id);

            if (quotation == null ||
                quotation.Status != "PendingReview")
            {
                return false;
            }

            // Debug update date
            Console.WriteLine("========== UPDATE DEBUG ==========");
            Console.WriteLine(
                $"Received delivery date: {dto.EstimatedDeliveryDate:O}"
            );
            Console.WriteLine(
                $"Received date kind: {dto.EstimatedDeliveryDate.Kind}"
            );
            Console.WriteLine(
                $"Current UTC date: {DateTime.UtcNow:O}"
            );
            Console.WriteLine("==================================");

            // Validate future delivery date
            if (dto.EstimatedDeliveryDate <= DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "Estimated delivery must be in the future."
                );
            }

            quotation.Price = dto.Price;
            quotation.AvailableQuantity = dto.AvailableQuantity;
            quotation.EstimatedDeliveryDate = dto.EstimatedDeliveryDate;

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var quotation = await _db.SupplierQuotations.FindAsync(id);

            if (quotation == null ||
                quotation.Status != "PendingReview")
            {
                return false;
            }

            if (await _db.SupplierOrders.AnyAsync(
                o => o.QuotationId == id))
            {
                throw new InvalidOperationException(
                    "Quotation is referenced by an order."
                );
            }

            _db.SupplierQuotations.Remove(quotation);

            await _db.SaveChangesAsync();

            return true;
        }
    }
}
