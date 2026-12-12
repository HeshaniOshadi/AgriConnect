using AgriConnectAdmin.Data;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectAdmin.Services
{
    public class UserActivityLogService : IUserActivityLogService
    {
        private readonly AdminDbContext _context;

        public UserActivityLogService(AdminDbContext context)
        {
            _context = context;
        }

        private static UserActivityLogResponseDto Map(
            UserActivityLog log) => new()
        {
            ActivityLogId = log.ActivityLogId,
            UserId = log.UserId,
            Action = log.Action,
            Description = log.Description,
            ActivityDate = log.ActivityDate
        };

        public async Task<IEnumerable<UserActivityLogResponseDto>>
            GetAllAsync()
        {
            var logs = await _context.UserActivityLogs
                .AsNoTracking()
                .OrderByDescending(l => l.ActivityDate)
                .ToListAsync();

            return logs.Select(Map);
        }

        public async Task<UserActivityLogResponseDto?>
            GetByIdAsync(int id)
        {
            var log = await _context.UserActivityLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.ActivityLogId == id);

            return log == null ? null : Map(log);
        }

        public async Task<UserActivityLogResponseDto> CreateAsync(
            CreateUserActivityLogDto dto)
        {
            bool userExists = await _context.SystemUsers
                .AnyAsync(u => u.UserId == dto.UserId);

            if (!userExists)
                throw new InvalidOperationException(
                    "System user does not exist.");

            var log = new UserActivityLog
            {
                UserId = dto.UserId,
                Action = dto.Action,
                Description = dto.Description,
                ActivityDate = DateTime.UtcNow
            };

            _context.UserActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            return Map(log);
        }
    }
}
