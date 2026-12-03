
using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectSupplier.Services
{
    public class SupplierOrderService : ISupplierOrderService
    {
        private readonly SupplierDbContext _db;

        public SupplierOrderService(SupplierDbContext db)
        {
            _db = db;
        }

        private static SupplierOrderResponseDto Map(SupplierOrder o) => new()
        {
            SupplierOrderId = o.SupplierOrderId,
            SupplierId = o.SupplierId,
            QuotationId = o.QuotationId,
            DeliveryStatus = o.DeliveryStatus,
            OrderDate = o.OrderDate,
            DeliveredAt = o.DeliveredAt
        };

        public async Task<IEnumerable<SupplierOrderResponseDto>> GetAllAsync()
        {
            var orders = await _db.SupplierOrders.AsNoTracking().ToListAsync();
            return orders.Select(Map);
        }

        public async Task<SupplierOrderResponseDto?> GetByIdAsync(int id)
        {
            var order = await _db.SupplierOrders.FindAsync(id);
            return order == null ? null : Map(order);
        }

        public async Task<SupplierOrderResponseDto> CreateAsync(
            CreateSupplierOrderDto dto)
        {
            if (!await _db.Suppliers.AnyAsync(s =>
                s.SupplierId == dto.SupplierId))
                throw new ArgumentException("Supplier not found.");

            var quotation = await _db.SupplierQuotations
                .FirstOrDefaultAsync(q => q.QuotationId == dto.QuotationId);

            if (quotation == null || quotation.SupplierId != dto.SupplierId)
                throw new ArgumentException("Invalid supplier quotation.");

            if (quotation.Status != "Approved")
                throw new InvalidOperationException(
                    "Quotation must be approved first.");

            if (await _db.SupplierOrders.AnyAsync(o =>
                o.QuotationId == dto.QuotationId))
                throw new InvalidOperationException(
                    "Order already exists for this quotation.");

            // TODO: Verify farmer confirmation through Farmer API.
            // Do not expose this creation endpoint in production
            // until confirmation and authorization are integrated.

            var order = new SupplierOrder
            {
                SupplierId = dto.SupplierId,
                QuotationId = dto.QuotationId,
                DeliveryStatus = "Pending"
            };

            _db.SupplierOrders.Add(order);
            await _db.SaveChangesAsync();
            return Map(order);
        }

        public async Task<bool> UpdateAsync(
            int id, UpdateSupplierOrderDto dto)
        {
            var order = await _db.SupplierOrders.FindAsync(id);
            if (order == null) return false;

            var next = dto.DeliveryStatus.Trim();

            bool allowed = (order.DeliveryStatus, next) switch
            {
                ("Pending", "Processing") => true,
                ("Processing", "Shipped") => true,
                ("Shipped", "Delivered") => true,
                _ => false
            };

            if (!allowed)
                throw new ArgumentException(
                    "Invalid delivery status transition.");

            order.DeliveryStatus = next;

            if (next == "Delivered")
                order.DeliveredAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _db.SupplierOrders.FindAsync(id);
            if (order == null) return false;

            if (order.DeliveryStatus != "Pending")
                throw new InvalidOperationException(
                    "Only pending orders can be deleted.");

            _db.SupplierOrders.Remove(order);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
