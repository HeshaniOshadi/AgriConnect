using AgriConnectSupplier.DTOs;

namespace AgriConnectSupplier.IServices
{
    public interface ISupplyProductService
    {
        Task<IEnumerable<SupplyProductResponseDto>>
            GetAllAsync();

        Task<SupplyProductResponseDto?>
            GetByIdAsync(int id);

        Task<SupplyProductResponseDto>
            CreateAsync(CreateSupplyProductDto dto);

        Task<bool> UpdateAsync(
            int id,
            UpdateSupplyProductDto dto);

        Task<bool> DeleteAsync(int id);

        // Get products belonging to a supplier
        Task<IEnumerable<SupplyProductResponseDto>>
            GetBySupplierIdAsync(int supplierId);

        // Get only a product owned by supplier
        Task<SupplyProductResponseDto?>
            GetOwnedProductAsync(
                int productId,
                int supplierId);

        // Create product for authenticated supplier
        Task<SupplyProductResponseDto>
            CreateForSupplierAsync(
                int supplierId,
                CreateSupplyProductDto dto);

        // Update only supplier's own product
        Task<bool> UpdateOwnedProductAsync(
            int productId,
            int supplierId,
            UpdateSupplyProductDto dto);

        // Delete only supplier's own product
        Task<bool> DeleteOwnedProductAsync(
            int productId,
            int supplierId);
    }
}
