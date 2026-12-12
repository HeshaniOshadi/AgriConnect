using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

using AgriConnectAdmin.Data;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgriConnectAdmin.Services
{
    public class SystemUserService : ISystemUserService
    {
        private readonly AdminDbContext _context;
        private readonly HttpClient _officerClient;
        private readonly ILogger<SystemUserService> _logger;

        public SystemUserService(
            AdminDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<SystemUserService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;

            _officerClient =
                httpClientFactory.CreateClient("OfficerApi");

            _logger = logger;

            // FORWARD AUTHENTICATED ADMIN JWT TOKEN

            var httpContext = httpContextAccessor.HttpContext;

            if (httpContext?.User.Identity?.IsAuthenticated == true
                && httpContext.User.IsInRole("Admin"))
            {
                var authorizationHeader =
                    httpContext.Request.Headers.Authorization.ToString();

                if (AuthenticationHeaderValue.TryParse(
                        authorizationHeader,
                        out var authorization)
                    && authorization != null
                    && string.Equals(
                        authorization.Scheme,
                        "Bearer",
                        StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(
                        authorization.Parameter))
                {
                    // LOCAL DEVELOPMENT OFFICER API ONLY

                    if (_officerClient.BaseAddress == null
                        || _officerClient.BaseAddress !=
                            new Uri("http://localhost:5186/"))
                    {
                        throw new InvalidOperationException(
                            "Unexpected Officer API address.");
                    }

                    _officerClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue(
                            "Bearer",
                            authorization.Parameter);
                }
            }
        }


        // MAP SYSTEM USER RESPONSE

        private static SystemUserResponseDto Map(SystemUser u) =>
            new()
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


        // GET LINKED OFFICER FROM OFFICER API

        private async Task<OfficerResponse?> GetOfficerAsync(
            int officerId)
        {
            using var response =
                await _officerClient.GetAsync(
                    $"api/Officers/{officerId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Officer API could not retrieve the linked officer " +
                    $"({(int)response.StatusCode}).");
            }

            return await response.Content
                .ReadFromJsonAsync<OfficerResponse>();
        }


        // MAP USER WITH LINKED OFFICER DETAILS

        private async Task<SystemUserResponseDto>
            MapWithOfficerAsync(SystemUser user)
        {
            var result = Map(user);

            if (user.Role == "Officer"
                && user.ExternalUserId is int officerId)
            {
                try
                {
                    var officer =
                        await GetOfficerAsync(officerId);

                    if (officer != null)
                    {
                        result.PhoneNumber =
                            officer.PhoneNumber;

                        result.Department =
                            officer.Department;
                    }
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Officer API unavailable while reading officer {OfficerId}",
                        officerId);
                }
                catch (TaskCanceledException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Officer API timed out while reading officer {OfficerId}",
                        officerId);
                }
            }

            return result;
        }


        // GET ALL SYSTEM USERS

        public async Task<IEnumerable<SystemUserResponseDto>>
            GetAllAsync()
        {
            var users = await _context.SystemUsers
                .AsNoTracking()
                .ToListAsync();

            return users.Select(Map).ToList();
        }


        // GET SYSTEM USER BY ID

        public async Task<SystemUserResponseDto?>
            GetByIdAsync(int id)
        {
            var user = await _context.SystemUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == id);

            return user == null
                ? null
                : await MapWithOfficerAsync(user);
        }


        // CREATE SYSTEM USER

        public async Task<SystemUserResponseDto> CreateAsync(
            CreateSystemUserDto dto)
        {
            if (await _context.SystemUsers.AnyAsync(
                    u => u.Email == dto.Email))
            {
                throw new InvalidOperationException(
                    "A user with this email already exists.");
            }


            // CREATE NON-OFFICER REGISTRY RECORD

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


            // VALIDATE OFFICER DETAILS

            if (dto.ExternalUserId.HasValue)
            {
                throw new InvalidOperationException(
                    "External User ID is generated automatically for new officers.");
            }

            if (string.IsNullOrWhiteSpace(dto.Department))
            {
                throw new InvalidOperationException(
                    "Department is required for Officer.");
            }


            // VALIDATE OFFICER ACCOUNT PASSWORD

            if (string.IsNullOrWhiteSpace(dto.Password)
                || dto.Password.Length < 8)
            {
                throw new InvalidOperationException(
                    "Officer password must contain at least 8 characters.");
            }

            // REGISTER OFFICER ACCOUNT THROUGH OFFICER API

            using var response =
                await _officerClient.PostAsJsonAsync(
                    "api/Officers/register",
                    new
                    {
                        dto.FullName,
                        dto.Email,
                        PhoneNumber = dto.PhoneNumber ?? "",
                        dto.Department,
                        dto.Password
                    });

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Officer API creation failed " +
                    $"({(int)response.StatusCode}).");
            }

            var officer = await response.Content
                .ReadFromJsonAsync<OfficerResponse>();

            if (officer == null || officer.OfficerId <= 0)
            {
                throw new InvalidOperationException(
                    "Officer API returned an invalid response. " +
                    "Check for an unlinked Officer record before retrying.");
            }


            // CREATE LINKED ADMIN SYSTEM USER RECORD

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
            }
            catch
            {
                // COMPENSATE IF ADMIN DATABASE SAVE FAILS

                try
                {
                    using var rollback =
                        await _officerClient.DeleteAsync(
                            $"api/Officers/{officer.OfficerId}");

                    if (!rollback.IsSuccessStatusCode)
                    {
                        _logger.LogError(
                            "Officer create rollback failed for {OfficerId}: {Status}",
                            officer.OfficerId,
                            rollback.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Officer create rollback request failed for {OfficerId}",
                        officer.OfficerId);
                }

                throw;
            }


            // RETURN CREATED USER DETAILS

            var result = Map(user);

            result.PhoneNumber = officer.PhoneNumber;

            result.Department = officer.Department;

            return result;
        }


        // UPDATE SYSTEM USER

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSystemUserDto dto)
        {
            var user =
                await _context.SystemUsers.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            if (await _context.SystemUsers.AnyAsync(
                    u => u.Email == dto.Email
                    && u.UserId != id))
            {
                throw new InvalidOperationException(
                    "Another user already uses this email.");
            }

            if ((user.Role == "Officer")
                != (dto.Role == "Officer"))
            {
                throw new InvalidOperationException(
                    "Changing to or from Officer role is not supported.");
            }


            // UPDATE NON-OFFICER REGISTRY RECORD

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


            // UPDATE LEGACY ADMIN-ONLY OFFICER

            if (user.ExternalUserId is not int officerId)
            {
                if (dto.ExternalUserId.HasValue)
                {
                    throw new InvalidOperationException(
                        "Cannot assign an Officer API ID through an Admin-only update.");
                }

                user.FullName = dto.FullName;
                user.Email = dto.Email;
                user.IsActive = dto.IsActive;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return true;
            }


            // PREVENT CHANGING LINKED OFFICER ID

            if (dto.ExternalUserId.HasValue
                && dto.ExternalUserId.Value != officerId)
            {
                throw new InvalidOperationException(
                    "External User ID cannot be changed for an Officer.");
            }


            // GET EXISTING OFFICER DETAILS

            var previous =
                await GetOfficerAsync(officerId);

            if (previous == null)
            {
                throw new InvalidOperationException(
                    "Linked Officer record does not exist.");
            }

            var department =
                string.IsNullOrWhiteSpace(dto.Department)
                    ? previous.Department
                    : dto.Department;

            var phone =
                dto.PhoneNumber ?? previous.PhoneNumber;

            if (string.IsNullOrWhiteSpace(department))
            {
                throw new InvalidOperationException(
                    "Department is required for Officer.");
            }


            // UPDATE OFFICER API RECORD

            using var updateResponse =
                await _officerClient.PutAsJsonAsync(
                    $"api/Officers/{officerId}",
                    new
                    {
                        dto.FullName,
                        dto.Email,
                        PhoneNumber = phone,
                        Department = department,
                        dto.IsActive
                    });

            if (!updateResponse.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Officer API update failed " +
                    $"({(int)updateResponse.StatusCode}).");
            }


            // UPDATE ADMIN DATABASE RECORD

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
                // RESTORE PREVIOUS OFFICER DETAILS

                try
                {
                    using var rollback =
                        await _officerClient.PutAsJsonAsync(
                            $"api/Officers/{officerId}",
                            new
                            {
                                previous.FullName,
                                previous.Email,
                                previous.PhoneNumber,
                                previous.Department,
                                previous.IsActive
                            });

                    if (!rollback.IsSuccessStatusCode)
                    {
                        _logger.LogError(
                            "Officer update rollback failed for {OfficerId}: {Status}",
                            officerId,
                            rollback.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Officer update rollback request failed for {OfficerId}",
                        officerId);
                }

                throw;
            }
        }


        // DELETE SYSTEM USER

        public async Task<bool> DeleteAsync(int id)
        {
            var user =
                await _context.SystemUsers.FindAsync(id);

            if (user == null)
            {
                return false;
            }


            // PROTECT EXISTING ACTIVITY LOGS

            if (await _context.UserActivityLogs.AnyAsync(
                    l => l.UserId == id))
            {
                throw new InvalidOperationException(
                    "Cannot delete a user with activity logs.");
            }


            // DELETE NON-OFFICER REGISTRY RECORD

            if (user.Role != "Officer")
            {
                _context.SystemUsers.Remove(user);

                await _context.SaveChangesAsync();

                return true;
            }


            // DELETE LEGACY ADMIN-ONLY OFFICER

            if (user.ExternalUserId is not int officerId)
            {
                _context.SystemUsers.Remove(user);

                await _context.SaveChangesAsync();

                return true;
            }


            // VERIFY LINKED OFFICER

            var officer =
                await GetOfficerAsync(officerId);

            if (officer == null)
            {
                throw new InvalidOperationException(
                    "Linked Officer record is missing; " +
                    "reconcile records before deleting.");
            }


            // BEGIN ADMIN DATABASE TRANSACTION

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            _context.SystemUsers.Remove(user);

            await _context.SaveChangesAsync();


            // DELETE LINKED OFFICER THROUGH OFFICER API

            using var response =
                await _officerClient.DeleteAsync(
                    $"api/Officers/{officerId}");

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Officer API deletion failed " +
                    $"({(int)response.StatusCode}); " +
                    "Admin deletion will be rolled back.");
            }


            // COMMIT ADMIN DATABASE TRANSACTION

            try
            {
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Officer {OfficerId} was deleted but Admin transaction " +
                    "commit failed. Manual reconciliation required for user {UserId}.",
                    officerId,
                    id);

                throw;
            }

            return true;
        }


        // OFFICER API RESPONSE MODEL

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
