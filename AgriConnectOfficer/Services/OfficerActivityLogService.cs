
using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Services
{
    public class OfficerActivityLogService : IOfficerActivityLogService
    {
        private readonly OfficerDbContext _context;

        public OfficerActivityLogService(OfficerDbContext context)
        {
            _context = context;
        }

        private static OfficerActivityLogResponseDto Map(OfficerActivityLog log)
        {
            return new OfficerActivityLogResponseDto
            {
                ActivityLogId = log.ActivityLogId,
                OfficerId = log.OfficerId,
                Action = log.Action,
                Description = log.Description,
                ActivityDate = log.ActivityDate
            };
        }

        public async Task<IEnumerable<OfficerActivityLogResponseDto>> GetAllAsync()
        {
            var logs = await _context.OfficerActivityLogs
                .AsNoTracking()
                .OrderByDescending(l => l.ActivityDate)
                .ToListAsync();

            return logs.Select(Map);
        }

        public async Task<OfficerActivityLogResponseDto?> GetByIdAsync(int id)
        {
            var log = await _context.OfficerActivityLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.ActivityLogId == id);

            return log == null ? null : Map(log);
        }

        public async Task<OfficerActivityLogResponseDto> CreateAsync(
            CreateOfficerActivityLogDto dto)
        {
            var officer = await _context.Officers.FindAsync(dto.OfficerId);

            if (officer == null)
                throw new InvalidOperationException("Officer does not exist.");

            var log = new OfficerActivityLog
            {
                OfficerId = dto.OfficerId,
                Action = dto.Action,
                Description = dto.Description,
                ActivityDate = DateTime.UtcNow
            };

            _context.OfficerActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            return Map(log);
        }
    }
}
