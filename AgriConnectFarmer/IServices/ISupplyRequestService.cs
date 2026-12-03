using AgriConnectFarmer.DTOs;

namespace AgriConnectFarmer.IServices
{
    public interface ISupplyRequestService
    {
        Task<IEnumerable<SupplyRequestResponseDto>> GetAllAsync();

        Task<SupplyRequestResponseDto?> GetByIdAsync(int id);

        Task<SupplyRequestResponseDto> CreateAsync(
            CreateSupplyRequestDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateSupplyRequestDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
