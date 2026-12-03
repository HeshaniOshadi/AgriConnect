using AgriConnectSupplier.DTOs;

namespace AgriConnectSupplier.IServices
{
    public interface ISupplierOrderService
    {
        Task<IEnumerable<SupplierOrderResponseDto>> GetAllAsync();
        Task<SupplierOrderResponseDto?> GetByIdAsync(int id);
        Task<SupplierOrderResponseDto> CreateAsync(CreateSupplierOrderDto dto);
        Task<bool> UpdateAsync(int id, UpdateSupplierOrderDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
