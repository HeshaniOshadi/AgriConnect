using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnectOfficer.DTOs;

namespace AgriConnectOfficer.IServices
{
    // OFFICER SERVICE

    public interface IOfficerService
    {
        Task<IEnumerable<OfficerResponseDto>> GetAllAsync();

        Task<OfficerResponseDto?> GetByIdAsync(int id);

        Task<OfficerResponseDto> CreateAsync(
            CreateOfficerDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateOfficerDto dto);

        Task<bool> DeleteAsync(int id);

        // OFFICER AUTHENTICATION

        Task<OfficerResponseDto> CreateAccountAsync(
            CreateOfficerAccountDto dto);

        Task<OfficerResponseDto?> LoginAsync(
            LoginOfficerDto dto);
    }


    // SUPPLY REQUEST REVIEW SERVICE

    public interface ISupplyRequestReviewService
    {
        Task<IEnumerable<SupplyRequestReviewResponseDto>>
            GetAllAsync();

        Task<SupplyRequestReviewResponseDto?>
            GetByIdAsync(int id);

        Task<SupplyRequestReviewResponseDto> CreateAsync(
            CreateSupplyRequestReviewDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateSupplyRequestReviewDto dto);

        Task<bool> DeleteAsync(int id);
    }


    // QUOTATION REVIEW SERVICE

    public interface IQuotationReviewService
    {
        Task<IEnumerable<QuotationReviewResponseDto>>
            GetAllAsync();

        Task<QuotationReviewResponseDto?>
            GetByIdAsync(int id);

        Task<QuotationReviewResponseDto> CreateAsync(
            CreateQuotationReviewDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateQuotationReviewDto dto);

        Task<bool> DeleteAsync(int id);
    }


    // OFFICER ACTIVITY LOG SERVICE

    public interface IOfficerActivityLogService
    {
        Task<IEnumerable<OfficerActivityLogResponseDto>>
            GetAllAsync();

        Task<OfficerActivityLogResponseDto?>
            GetByIdAsync(int id);

        Task<OfficerActivityLogResponseDto> CreateAsync(
            CreateOfficerActivityLogDto dto);
    }
}
