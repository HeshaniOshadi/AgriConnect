
using AgriConnectFarmer.Data;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectFarmer.Services
{
    public class SupplyRequestService : ISupplyRequestService
    {
        private readonly FarmerDbContext _context;

        public SupplyRequestService(FarmerDbContext context)
        {
            _context = context;
        }

        private static SupplyRequestResponseDto MapToDto(
            SupplyRequest request)
        {
            return new SupplyRequestResponseDto
            {
                SupplyRequestId = request.SupplyRequestId,
                FarmerId = request.FarmerId,
                SupplyName = request.SupplyName,
                Quantity = request.Quantity,
                Description = request.Description,
                Status = request.Status,
                RequestedAt = request.RequestedAt
            };
        }

        public async Task<IEnumerable<SupplyRequestResponseDto>>
            GetAllAsync()
        {
            var requests = await _context.SupplyRequests
                .AsNoTracking()
                .ToListAsync();

            return requests.Select(MapToDto);
        }

        public async Task<SupplyRequestResponseDto?>
            GetByIdAsync(int id)
        {
            var request = await _context.SupplyRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    r => r.SupplyRequestId == id);

            return request == null ? null : MapToDto(request);
        }

        public async Task<SupplyRequestResponseDto> CreateAsync(
            CreateSupplyRequestDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == dto.FarmerId);

            if (!farmerExists)
                throw new KeyNotFoundException("Farmer not found.");

            var request = new SupplyRequest
            {
                FarmerId = dto.FarmerId,
                SupplyName = dto.SupplyName,
                Quantity = dto.Quantity,
                Description = dto.Description,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            _context.SupplyRequests.Add(request);
            await _context.SaveChangesAsync();

            return MapToDto(request);
        }

        public async Task<bool> UpdateAsync(
            int id, UpdateSupplyRequestDto dto)
        {
            var request = await _context.SupplyRequests.FindAsync(id);

            if (request == null)
                return false;

            if (request.Status != "Pending")
                return false;

            request.SupplyName = dto.SupplyName;
            request.Quantity = dto.Quantity;
            request.Description = dto.Description;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.SupplyRequests.FindAsync(id);

            if (request == null)
                return false;

            if (request.Status != "Pending")
                return false;

            _context.SupplyRequests.Remove(request);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
