using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnectAdmin.DTOs;

namespace AgriConnectAdmin.IServices
{
    // ADMIN SERVICE INTERFACE

    public interface IAdminService
    {
        Task<IEnumerable<AdminResponseDto>> GetAllAsync();

        Task<AdminResponseDto?> GetByIdAsync(int id);

        Task<AdminResponseDto> CreateAsync(
            CreateAdminDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateAdminDto dto);

        Task<bool> DeleteAsync(int id);


        // CREATE ADMIN ACCOUNT WITH PASSWORD

        Task<AdminResponseDto> CreateAccountAsync(
            CreateAdminAccountDto dto);


        // ADMIN LOGIN

        Task<AdminResponseDto?> LoginAsync(
            LoginAdminDto dto);
    }


    // SYSTEM USER SERVICE INTERFACE

    public interface ISystemUserService
    {
        Task<IEnumerable<SystemUserResponseDto>> GetAllAsync();

        Task<SystemUserResponseDto?> GetByIdAsync(int id);

        Task<SystemUserResponseDto> CreateAsync(
            CreateSystemUserDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateSystemUserDto dto);

        Task<bool> DeleteAsync(int id);
    }


    // USER ACTIVITY LOG SERVICE INTERFACE

    public interface IUserActivityLogService
    {
        Task<IEnumerable<UserActivityLogResponseDto>> GetAllAsync();

        Task<UserActivityLogResponseDto?> GetByIdAsync(int id);

        Task<UserActivityLogResponseDto> CreateAsync(
            CreateUserActivityLogDto dto);
    }


    // SYSTEM ANNOUNCEMENT SERVICE INTERFACE

    public interface ISystemAnnouncementService
    {
        Task<IEnumerable<SystemAnnouncementResponseDto>> GetAllAsync();

        Task<SystemAnnouncementResponseDto?> GetByIdAsync(int id);

        Task<SystemAnnouncementResponseDto> CreateAsync(
            CreateSystemAnnouncementDto dto);

        Task<bool> UpdateAsync(
            int id, UpdateSystemAnnouncementDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
