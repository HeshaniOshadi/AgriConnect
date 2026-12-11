using AgriConnectFarmer.DTOs;

namespace AgriConnectFarmer.IServices
{
    public interface IFarmerService
    {
        Task<IEnumerable<FarmerResponseDto>> GetAllFarmersAsync();

        Task<FarmerResponseDto?> GetFarmerByIdAsync(int id);

        Task<FarmerResponseDto> CreateFarmerAsync(CreateFarmerDto dto);

        Task<bool> UpdateFarmerAsync(int id, UpdateFarmerDto dto);

        Task<bool> DeleteFarmerAsync(int id);

        Task<FarmerResponseDto?> ValidateFarmerLoginAsync(FarmerLoginDto dto);
    }
}
