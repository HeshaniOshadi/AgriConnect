using AgriConnectSupplier.DTOs;

namespace AgriConnectSupplier.IServices
{
    public interface ISupplierOrderService
    {
        // GET ALL SUPPLIER ORDERS
        Task<IEnumerable<SupplierOrderResponseDto>>
            GetAllAsync();

        // GET ORDER BY ID
        Task<SupplierOrderResponseDto?>
            GetByIdAsync(int id);

        // EXISTING ORDER CREATION
        Task<SupplierOrderResponseDto>
            CreateAsync(CreateSupplierOrderDto dto);

        // FARMER QUOTATION CONFIRMATION
        Task<SupplierOrderResponseDto>
            ConfirmQuotationAsync(
                int farmerId,
                ConfirmQuotationDto dto);

        // UPDATE DELIVERY STATUS
        Task<bool> UpdateAsync(
            int id,
            UpdateSupplierOrderDto dto);

        // DELETE ORDER
        Task<bool> DeleteAsync(int id);
    }
}