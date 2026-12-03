using AgriConnectAdmin.Data;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectAdmin.Services
{
    public class SystemAnnouncementService
        : ISystemAnnouncementService
    {
        private readonly AdminDbContext _context;

        public SystemAnnouncementService(AdminDbContext context)
        {
            _context = context;
        }

        private static SystemAnnouncementResponseDto Map(
            SystemAnnouncement a) => new()
        {
            AnnouncementId = a.AnnouncementId,
            AdminId = a.AdminId,
            Title = a.Title,
            Message = a.Message,
            IsPublished = a.IsPublished,
            CreatedAt = a.CreatedAt
        };

        public async Task<IEnumerable<SystemAnnouncementResponseDto>>
            GetAllAsync()
        {
            var announcements = await _context.SystemAnnouncements
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return announcements.Select(Map);
        }

        public async Task<SystemAnnouncementResponseDto?>
            GetByIdAsync(int id)
        {
            var announcement = await _context.SystemAnnouncements
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AnnouncementId == id);

            return announcement == null ? null : Map(announcement);
        }

        public async Task<SystemAnnouncementResponseDto> CreateAsync(
            CreateSystemAnnouncementDto dto)
        {
            bool adminExists = await _context.Admins
                .AnyAsync(a => a.AdminId == dto.AdminId && a.IsActive);

            if (!adminExists)
                throw new InvalidOperationException(
                    "Active admin not found.");

            var announcement = new SystemAnnouncement
            {
                AdminId = dto.AdminId,
                Title = dto.Title,
                Message = dto.Message,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.SystemAnnouncements.Add(announcement);
            await _context.SaveChangesAsync();

            return Map(announcement);
        }

        public async Task<bool> UpdateAsync(
            int id, UpdateSystemAnnouncementDto dto)
        {
            var announcement = await _context.SystemAnnouncements
                .FindAsync(id);

            if (announcement == null) return false;

            announcement.Title = dto.Title;
            announcement.Message = dto.Message;
            announcement.IsPublished = dto.IsPublished;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var announcement = await _context.SystemAnnouncements
                .FindAsync(id);

            if (announcement == null) return false;

            _context.SystemAnnouncements.Remove(announcement);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
