
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        // MAP ORDER RESPONSE
        private static FarmerOrderResponseDto MapOrder(
            FarmerOrder order)
        {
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

        // GET ALL ORDERS
        public async Task<IEnumerable<FarmerOrderResponseDto>>
            GetAllOrdersAsync()
        {
            var orders = await _context.FarmerOrders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrder).ToList();
        }

        // GET ORDER BY ID
        public async Task<FarmerOrderResponseDto?>
            GetOrderByIdAsync(int id)
        {
            var order = await _context.FarmerOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.FarmerOrderId == id);

            return order == null ? null : MapOrder(order);
        }

        // CREATE ORDER
        public async Task<FarmerOrderResponseDto>
            CreateOrderAsync(CreateFarmerOrderDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == dto.FarmerId);

            if (!farmerExists)
                throw new ArgumentException(
                    "Farmer does not exist.");

            var crop = await _context.CropListings
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == dto.CropListingId);

            if (crop == null)
                throw new ArgumentException(
                    "Crop listing does not exist.");

            if (!crop.IsAvailable)
                throw new InvalidOperationException(
                    "Crop listing is not available.");

            if (dto.Quantity <= 0 ||
                dto.Quantity > crop.Quantity)
            {
                throw new ArgumentException(
                    "Invalid quantity or insufficient crop quantity.");
            }

            var order = new FarmerOrder
            {
                FarmerId = dto.FarmerId,
                CropListingId = dto.CropListingId,
                Quantity = dto.Quantity,
                TotalAmount =
                    dto.Quantity * crop.PricePerUnit,
                Status = "Pending",
                OrderDate = DateTime.UtcNow
            };

            _context.FarmerOrders.Add(order);

            await _context.SaveChangesAsync();

            return MapOrder(order);
        }

        // UPDATE PENDING ORDER
        public async Task<bool> UpdateOrderAsync(
            int id, UpdateFarmerOrderDto dto)
        {
            var order = await _context.FarmerOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.FarmerOrderId == id);

            if (order == null ||
                order.Status != "Pending")
            {
                return false;
            }

            var crop = await _context.CropListings
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.CropListingId == order.CropListingId);

            if (crop == null || !crop.IsAvailable)
                return false;

            if (dto.Quantity <= 0 ||
                dto.Quantity > crop.Quantity)
            {
                return false;
            }

            var totalAmount =
                dto.Quantity * crop.PricePerUnit;

            var updated = await _context.FarmerOrders
                .Where(o =>
                    o.FarmerOrderId == id &&
                    o.Status == "Pending" &&
                    o.Quantity == order.Quantity &&
                    o.TotalAmount == order.TotalAmount)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(o => o.Quantity,
                        dto.Quantity)
                    .SetProperty(o => o.TotalAmount,
                        totalAmount));

            return updated == 1;
        }

        // UPDATE ORDER STATUS AND MANAGE STOCK
        public async Task<bool> UpdateOrderStatusAsync(
            int id,
            int farmerId,
            UpdateFarmerOrderStatusDto dto)
        {
            var newStatus = dto.Status;

            if (newStatus != "Confirmed" &&
                newStatus != "Completed" &&
                newStatus != "Cancelled")
            {
                return false;
            }

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            try
            {
                var order = await _context.FarmerOrders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o =>
                        o.FarmerOrderId == id &&
                        o.FarmerId == farmerId);

                if (order == null)
                    return false;

                // Prevent duplicate status processing
                if (order.Status == newStatus)
                {
                    await transaction.CommitAsync();
                    return true;
                }

                var oldStatus = order.Status;

                var validTransition =
                    (oldStatus == "Pending" &&
                        (newStatus == "Confirmed" ||
                         newStatus == "Cancelled"))
                    ||
                    (oldStatus == "Confirmed" &&
                        (newStatus == "Completed" ||
                         newStatus == "Cancelled"));

                if (!validTransition)
                    return false;

                // Atomically claim the status transition
                var updatedOrder =
                    await _context.FarmerOrders
                        .Where(o =>
                            o.FarmerOrderId == id &&
                            o.FarmerId == farmerId &&
                            o.Status == oldStatus &&
                            o.Quantity == order.Quantity &&
                            o.TotalAmount == order.TotalAmount)
                        .ExecuteUpdateAsync(setters =>
                            setters.SetProperty(
                                o => o.Status,
                                newStatus));

                if (updatedOrder != 1)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // CONFIRM ORDER: DEDUCT STOCK
                if (oldStatus == "Pending" &&
                    newStatus == "Confirmed")
                {
                    var updatedCrop =
                        await _context.CropListings
                            .Where(c =>
                                c.CropListingId ==
                                    order.CropListingId &&
                                c.IsAvailable &&
                                c.Quantity >= order.Quantity)
                            .ExecuteUpdateAsync(setters =>
                                setters
                                    .SetProperty(
                                        c => c.Quantity,
                                        c => c.Quantity -
                                            order.Quantity)
                                    .SetProperty(
                                        c => c.IsAvailable,
                                        c => c.Quantity >
                                            order.Quantity));

                    if (updatedCrop != 1)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }
                }

                // CANCEL CONFIRMED ORDER: RESTORE STOCK
                if (oldStatus == "Confirmed" &&
                    newStatus == "Cancelled")
                {
                    var restoredCrop =
                        await _context.CropListings
                            .Where(c =>
                                c.CropListingId ==
                                    order.CropListingId)
                            .ExecuteUpdateAsync(setters =>
                                setters
                                    .SetProperty(
                                        c => c.Quantity,
                                        c => c.Quantity +
                                            order.Quantity)
                                    .SetProperty(
                                        c => c.IsAvailable,
                                        true));

                    if (restoredCrop != 1)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // DELETE PENDING ORDER
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var deleted = await _context.FarmerOrders
                .Where(o =>
                    o.FarmerOrderId == id &&
                    o.Status == "Pending")
                .ExecuteDeleteAsync();

            return deleted == 1;
        }
    }
}
