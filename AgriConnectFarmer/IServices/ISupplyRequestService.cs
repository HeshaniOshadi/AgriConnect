
using AgriConnectFarmer.DTOs;

namespace AgriConnectFarmer.IServices
{
    public interface ISupplyRequestService
    {
        // GET ALL SUPPLY REQUESTS

        Task<IEnumerable<SupplyRequestResponseDto>>
            GetAllAsync();

        // GET SUPPLY REQUEST BY ID

        Task<SupplyRequestResponseDto?>
            GetByIdAsync(int id);

        // CREATE SUPPLY REQUEST

        Task<SupplyRequestResponseDto> CreateAsync(
            CreateSupplyRequestDto dto);

        // UPDATE SUPPLY REQUEST

        Task<bool> UpdateAsync(
            int id, UpdateSupplyRequestDto dto);

        // DELETE SUPPLY REQUEST

        Task<bool> DeleteAsync(int id);

        // OFFICER APPROVAL OR REJECTION

        Task<bool> UpdateStatusAsync(
            int id, string status);

        // FARMER QUOTATION CONFIRMATION

        Task<SupplyRequestSynchronizationResponseDto>
            ConfirmQuotationAsync(
                int id,
                int farmerId,
                ConfirmQuotationDto dto);

        // SYNCHRONIZE SUPPLIER ORDER STATUS

        Task<SupplyRequestSynchronizationResponseDto>
            SynchronizeOrderStatusAsync(
                int id,
                int farmerId);
    }
}
