using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnectSupplier.DTOs;

namespace AgriConnectSupplier.IServices
{
    public interface ISupplierService
    {
        // Get all suppliers
        Task<IEnumerable<SupplierResponseDto>> GetAllAsync();

        // Get supplier by ID
        Task<SupplierResponseDto?> GetByIdAsync(int id);

        // Existing supplier creation
        Task<SupplierResponseDto> CreateAsync(CreateSupplierDto dto);

        // Register supplier with password
        Task<SupplierResponseDto> RegisterAsync(RegisterSupplierDto dto);
        Task<SupplierResponseDto?> LoginAsync(LoginSupplierDto dto);

        // Update supplier
        Task<bool> UpdateAsync(int id, UpdateSupplierDto dto);

        // Delete supplier
        Task<bool> DeleteAsync(int id);
    }
}
