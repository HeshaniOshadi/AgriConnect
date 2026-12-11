using AgriConnectSupplier.DTOs;

namespace AgriConnectSupplier.IServices
{
    public interface ISupplierQuotationService
    {
        Task<IEnumerable<SupplierQuotationResponseDto>> GetAllAsync();

        Task<SupplierQuotationResponseDto?> GetByIdAsync(int id);

        Task<SupplierQuotationResponseDto> CreateAsync(
            CreateSupplierQuotationDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateSupplierQuotationDto dto);

        Task<bool> DeleteAsync(int id);

        // UPDATE QUOTATION STATUS - OFFICER APPROVAL

        Task<bool> UpdateStatusAsync(int id, string status);
    }
}
