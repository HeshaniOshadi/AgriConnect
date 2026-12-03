using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnectFarmer.DTOs;

namespace AgriConnectFarmer.IServices
{
    public interface ICropListingService
    {
        Task<IEnumerable<CropListingResponseDto>> GetAllCropListingsAsync();

        Task<CropListingResponseDto?> GetCropListingByIdAsync(int id);

        Task<CropListingResponseDto> CreateCropListingAsync(
            CreateCropListingDto dto);

        Task<bool> UpdateCropListingAsync(
            int id, UpdateCropListingDto dto);

        Task<bool> DeleteCropListingAsync(int id);
    }
}
