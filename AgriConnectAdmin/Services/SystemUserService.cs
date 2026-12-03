using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AgriConnectAdmin.Data;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgriConnectAdmin.Services
{
    public class SystemUserService : ISystemUserService
    {
        private readonly AdminDbContext _context;
        private readonly HttpClient _officerClient;
        private readonly ILogger<SystemUserService> _logger;

        public SystemUserService(AdminDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<SystemUserService> logger)
        {
            _context = context;
            _officerClient = httpClientFactory.CreateClient("OfficerApi");
            _logger = logger;
        }

        private static SystemUserResponseDto Map(SystemUser u) => new()
        {
            UserId = u.UserId,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role,
            ExternalUserId = u.ExternalUserId,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        };

        private async Task<OfficerResponse?> GetOfficerAsync(int officerId)
        {
            using var response = await _officerClient.GetAsync($"api/Officers/{officerId}");
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("Officer API could not retrieve the linked officer.");
            return await response.Content.ReadFromJsonAsync<OfficerResponse>();
        }

        private async Task<SystemUserResponseDto> MapWithOfficerAsync(SystemUser user)
        {
            var result = Map(user);
            if (user.Role == "Officer" && user.ExternalUserId is int officerId)
            {
                try
                {
                    var officer = await GetOfficerAsync(officerId);
                    if (officer != null)
                    {
                        result.PhoneNumber = officer.PhoneNumber;
                        result.Department = officer.Department;
                    }
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogWarning(ex, "Officer API unavailable while reading officer {OfficerId}", officerId);
                }
                catch (TaskCanceledException ex)
                {
                    _logger.LogWarning(ex, "Officer API timed out while reading officer {OfficerId}", officerId);
                }
            }
            return result;
        }

        public async Task<IEnumerable<SystemUserResponseDto>> GetAllAsync()
        {
            var users = await _context.SystemUsers.AsNoTracking().ToListAsync();
           
            return users.Select(Map).ToList();
        }

        public async Task<SystemUserResponseDto?> GetByIdAsync(int id)
        {
            var user = await _context.SystemUsers.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == id);
            return user == null ? null : await MapWithOfficerAsync(user);
        }

        public async Task<SystemUserResponseDto> CreateAsync(CreateSystemUserDto dto)
        {
            if (await _context.SystemUsers.AnyAsync(u => u.Email == dto.Email))
                throw new InvalidOperationException("A user with this email already exists.");

            if (dto.Role != "Officer")
            {
                var normalUser = new SystemUser
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Role = dto.Role,
                    ExternalUserId = dto.ExternalUserId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.SystemUsers.Add(normalUser);
                await _context.SaveChangesAsync();
                return Map(normalUser);
            }

            if (dto.ExternalUserId.HasValue)
                throw new InvalidOperationException("External User ID is generated automatically for new officers.");
            if (string.IsNullOrWhiteSpace(dto.Department))
                throw new InvalidOperationException("Department is required for Officer.");

            using var response = await _officerClient.PostAsJsonAsync("api/Officers", new
            {
                dto.FullName,
                dto.Email,
                PhoneNumber = dto.PhoneNumber ?? "",
                dto.Department
            });
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Officer API creation failed ({(int)response.StatusCode}).");

            var officer = await response.Content.ReadFromJsonAsync<OfficerResponse>();
            if (officer == null || officer.OfficerId <= 0)
                throw new InvalidOperationException("Officer API returned an invalid response. Check for an unlinked Officer record before retrying.");

            var user = new SystemUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = "Officer",
                ExternalUserId = officer.OfficerId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            try
            {
                _context.SystemUsers.Add(user);
                await _context.SaveChangesAsync();
                return await MapWithOfficerAsync(user);
            }
            catch
            {
                try
                {
                    using var rollback = await _officerClient.DeleteAsync($"api/Officers/{officer.OfficerId}");
                    if (!rollback.IsSuccessStatusCode)
                        _logger.LogError("Officer create rollback failed for {OfficerId}: {Status}", officer.OfficerId, rollback.StatusCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Officer create rollback request failed for {OfficerId}", officer.OfficerId);
                }
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateSystemUserDto dto)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user == null) return false;
            if (await _context.SystemUsers.AnyAsync(u => u.Email == dto.Email && u.UserId != id))
                throw new InvalidOperationException("Another user already uses this email.");

            if ((user.Role == "Officer") != (dto.Role == "Officer"))
                throw new InvalidOperationException("Changing to or from Officer role is not supported.");

            if (user.Role != "Officer")
            {
                user.FullName = dto.FullName;
                user.Email = dto.Email;
                user.Role = dto.Role;
                user.ExternalUserId = dto.ExternalUserId;
                user.IsActive = dto.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }

            if (user.ExternalUserId is not int officerId)
            {
                // Legacy Admin-only Officer: update the Admin record only.
                if (dto.ExternalUserId.HasValue)
                    throw new InvalidOperationException("Cannot assign an Officer API ID through an Admin-only update.");
                user.FullName = dto.FullName;
                user.Email = dto.Email;
                user.IsActive = dto.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            if (dto.ExternalUserId.HasValue && dto.ExternalUserId.Value != officerId)
                throw new InvalidOperationException("External User ID cannot be changed for an Officer.");

            var previous = await GetOfficerAsync(officerId);
            if (previous == null)
                throw new InvalidOperationException("Linked Officer record does not exist.");

            var department = string.IsNullOrWhiteSpace(dto.Department)
                ? previous.Department : dto.Department;
            var phone = dto.PhoneNumber ?? previous.PhoneNumber;
            if (string.IsNullOrWhiteSpace(department))
                throw new InvalidOperationException("Department is required for Officer.");

            using var updateResponse = await _officerClient.PutAsJsonAsync($"api/Officers/{officerId}", new
            {
                dto.FullName,
                dto.Email,
                PhoneNumber = phone,
                Department = department,
                dto.IsActive
            });
            if (!updateResponse.IsSuccessStatusCode)
                throw new InvalidOperationException($"Officer API update failed ({(int)updateResponse.StatusCode}).");

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.IsActive = dto.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                try
                {
                    using var rollback = await _officerClient.PutAsJsonAsync($"api/Officers/{officerId}", new
                    {
                        previous.FullName,
                        previous.Email,
                        previous.PhoneNumber,
                        previous.Department,
                        previous.IsActive
                    });
                    if (!rollback.IsSuccessStatusCode)
                        _logger.LogError("Officer update rollback failed for {OfficerId}: {Status}", officerId, rollback.StatusCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Officer update rollback request failed for {OfficerId}", officerId);
                }
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.SystemUsers.FindAsync(id);
            if (user == null) return false;
            if (await _context.UserActivityLogs.AnyAsync(l => l.UserId == id))
                throw new InvalidOperationException("Cannot delete a user with activity logs.");

            if (user.Role != "Officer")
            {
                _context.SystemUsers.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }

            if (user.ExternalUserId is not int officerId)
            {
                // No linked Officer API record: delete only the Admin-side legacy record.
                _context.SystemUsers.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }

            // SQL transaction can roll back the Admin deletion if Officer API refuses deletion.
            // It cannot make the two separate databases fully atomic.
            await using var transaction = await _context.Database.BeginTransactionAsync();
            _context.SystemUsers.Remove(user);
            await _context.SaveChangesAsync();

            var officer = await GetOfficerAsync(officerId);
            if (officer == null)
                throw new InvalidOperationException("Linked Officer record is missing; reconcile records before deleting.");

            using var response = await _officerClient.DeleteAsync($"api/Officers/{officerId}");
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Officer API deletion failed ({(int)response.StatusCode}); Admin deletion will be rolled back.");

            try
            {
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex,
                    "Officer {OfficerId} was deleted but Admin transaction commit failed. Manual reconciliation required for user {UserId}.",
                    officerId, id);
                throw;
            }
            return true;
        }

        private sealed class OfficerResponse
        {
            public int OfficerId { get; set; }
            public string FullName { get; set; } = "";
            public string Email { get; set; } = "";
            public string PhoneNumber { get; set; } = "";
            public string Department { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}
