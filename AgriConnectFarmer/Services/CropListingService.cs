
using AgriConnectFarmer.Data;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectFarmer.Services
{
    public class CropListingService : ICropListingService
    {
        private readonly FarmerDbContext _context;

        public CropListingService(FarmerDbContext context)
        {
            _context = context;
        }

        private static CropListingResponseDto MapToDto(CropListing crop)
        {
            return new CropListingResponseDto
            {
                CropListingId = crop.CropListingId,
                FarmerId = crop.FarmerId,
                CropName = crop.CropName,
                Quantity = crop.Quantity,
                PricePerUnit = crop.PricePerUnit,
                Unit = crop.Unit,
                IsAvailable = crop.IsAvailable,
                CreatedAt = crop.CreatedAt
            };
        }

        public async Task<IEnumerable<CropListingResponseDto>>
            GetAllCropListingsAsync()
        {
            var crops = await _context.CropListings
                .AsNoTracking()
                .ToListAsync();

            return crops.Select(MapToDto);
        }

        public async Task<CropListingResponseDto?>
            GetCropListingByIdAsync(int id)
        {
            var crop = await _context.CropListings
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CropListingId == id);

            return crop == null ? null : MapToDto(crop);
        }

        public async Task<CropListingResponseDto>
            CreateCropListingAsync(CreateCropListingDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == dto.FarmerId);

            if (!farmerExists)
            {
                throw new KeyNotFoundException("Farmer not found.");
            }

            var crop = new CropListing
            {
                FarmerId = dto.FarmerId,
                CropName = dto.CropName,
                Quantity = dto.Quantity,
                PricePerUnit = dto.PricePerUnit,
                Unit = dto.Unit,
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            _context.CropListings.Add(crop);
            await _context.SaveChangesAsync();

            return MapToDto(crop);
        }

        public async Task<bool> UpdateCropListingAsync(
            int id, UpdateCropListingDto dto)
        {
            var crop = await _context.CropListings.FindAsync(id);

            if (crop == null)
                return false;

            crop.CropName = dto.CropName;
            crop.Quantity = dto.Quantity;
            crop.PricePerUnit = dto.PricePerUnit;
            crop.Unit = dto.Unit;
            crop.IsAvailable = dto.IsAvailable;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCropListingAsync(int id)
        {
            var crop = await _context.CropListings.FindAsync(id);

            if (crop == null)
                return false;

            _context.CropListings.Remove(crop);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
