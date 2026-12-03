using AgriConnectFarmer.Data;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectFarmer.Services
{
    public class FarmerOrderService : IFarmerOrderService
    {
        private readonly FarmerDbContext _context;

        public FarmerOrderService(FarmerDbContext context)
        {
            _context = context;
        }

        // GET ALL ORDERS
        public async Task<IEnumerable<FarmerOrderResponseDto>> GetAllOrdersAsync()
        {
            return await _context.FarmerOrders
                .AsNoTracking()
                .Select(o => new FarmerOrderResponseDto
                {
                    FarmerOrderId = o.FarmerOrderId,
                    FarmerId = o.FarmerId,
                    CropListingId = o.CropListingId,
                    Quantity = o.Quantity,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    OrderDate = o.OrderDate
                })
                .ToListAsync();
        }

        // GET ORDER BY ID
        public async Task<FarmerOrderResponseDto?> GetOrderByIdAsync(int id)
        {
            return await _context.FarmerOrders
                .AsNoTracking()
                .Where(o => o.FarmerOrderId == id)
                .Select(o => new FarmerOrderResponseDto
                {
                    FarmerOrderId = o.FarmerOrderId,
                    FarmerId = o.FarmerId,
                    CropListingId = o.CropListingId,
                    Quantity = o.Quantity,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    OrderDate = o.OrderDate
                })
                .FirstOrDefaultAsync();
        }

        // CREATE ORDER
        public async Task<FarmerOrderResponseDto> CreateOrderAsync(
            CreateFarmerOrderDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == dto.FarmerId);

            if (!farmerExists)
                throw new ArgumentException("Farmer does not exist.");

            var crop = await _context.CropListings
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == dto.CropListingId);

            if (crop == null)
                throw new ArgumentException("Crop listing does not exist.");

            if (!crop.IsAvailable)
                throw new InvalidOperationException(
                    "Crop listing is not available.");

            if (dto.Quantity <= 0 || dto.Quantity > crop.Quantity)
                throw new ArgumentException(
                    "Invalid quantity or insufficient crop quantity.");

            var order = new FarmerOrder
            {
                FarmerId = dto.FarmerId,
                CropListingId = dto.CropListingId,
                Quantity = dto.Quantity,
                TotalAmount = dto.Quantity * crop.PricePerUnit,
                Status = "Pending",
                OrderDate = DateTime.UtcNow
            };

            _context.FarmerOrders.Add(order);
            await _context.SaveChangesAsync();

            return new FarmerOrderResponseDto
            {
                FarmerOrderId = order.FarmerOrderId,
                FarmerId = order.FarmerId,
                CropListingId = order.CropListingId,
                Quantity = order.Quantity,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                OrderDate = order.OrderDate
            };
        }

        // UPDATE ORDER
        public async Task<bool> UpdateOrderAsync(
            int id, UpdateFarmerOrderDto dto)
        {
            var order = await _context.FarmerOrders
                .FirstOrDefaultAsync(o => o.FarmerOrderId == id);

            if (order == null || order.Status != "Pending")
                return false;

            var crop = await _context.CropListings
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == order.CropListingId);

            if (crop == null || !crop.IsAvailable)
                return false;

            if (dto.Quantity <= 0 || dto.Quantity > crop.Quantity)
                return false;

            order.Quantity = dto.Quantity;
            order.TotalAmount = dto.Quantity * crop.PricePerUnit;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE ORDER
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _context.FarmerOrders
                .FirstOrDefaultAsync(o => o.FarmerOrderId == id);

            if (order == null || order.Status != "Pending")
                return false;

            _context.FarmerOrders.Remove(order);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
