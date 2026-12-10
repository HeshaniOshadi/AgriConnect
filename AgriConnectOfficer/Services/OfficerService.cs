using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Services
{
    public class OfficerService : IOfficerService
    {
        private readonly OfficerDbContext _context;

        private readonly PasswordHasher<Officer> _passwordHasher
            = new PasswordHasher<Officer>();

        public OfficerService(OfficerDbContext context)
        {
            _context = context;
        }

        // MAP OFFICER RESPONSE

        private static OfficerResponseDto Map(Officer officer)
        {
            return new OfficerResponseDto
            {
                OfficerId = officer.OfficerId,
                FullName = officer.FullName,
                Email = officer.Email,
                PhoneNumber = officer.PhoneNumber,
                Department = officer.Department,
                IsActive = officer.IsActive,
                CreatedAt = officer.CreatedAt
            };
        }

        // GET ALL OFFICERS

        public async Task<IEnumerable<OfficerResponseDto>> GetAllAsync()
        {
            return await _context.Officers
                .AsNoTracking()
                .Select(o => new OfficerResponseDto
                {
                    OfficerId = o.OfficerId,
                    FullName = o.FullName,
                    Email = o.Email,
                    PhoneNumber = o.PhoneNumber,
                    Department = o.Department,
                    IsActive = o.IsActive,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();
        }

        // GET OFFICER BY ID

        public async Task<OfficerResponseDto?> GetByIdAsync(int id)
        {
            var officer = await _context.Officers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OfficerId == id);

            return officer == null ? null : Map(officer);
        }

        // CREATE OFFICER

        public async Task<OfficerResponseDto> CreateAsync(
            CreateOfficerDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _context.Officers.AnyAsync(
                o => o.Email.ToLower() == email))
            {
                throw new InvalidOperationException(
                    "Officer email already exists.");
            }

            var officer = new Officer
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                Department = dto.Department,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Officers.Add(officer);

            await _context.SaveChangesAsync();

            return Map(officer);
        }

        // CREATE OFFICER ACCOUNT WITH PASSWORD

        public async Task<OfficerResponseDto> CreateAccountAsync(
            CreateOfficerAccountDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _context.Officers.AnyAsync(
                o => o.Email.ToLower() == email))
            {
                throw new InvalidOperationException(
                    "Officer email already exists.");
            }

            var officer = new Officer
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                Department = dto.Department,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            officer.PasswordHash =
                _passwordHasher.HashPassword(
                    officer,
                    dto.Password
                );

            _context.Officers.Add(officer);

            await _context.SaveChangesAsync();

            return Map(officer);
        }

        // OFFICER LOGIN

        public async Task<OfficerResponseDto?> LoginAsync(
            LoginOfficerDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var officer = await _context.Officers
                .FirstOrDefaultAsync(
                    o => o.Email.ToLower() == email);

            if (officer == null)
            {
                return null;
            }

            if (!officer.IsActive)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(officer.PasswordHash))
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                officer,
                officer.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                officer.PasswordHash =
                    _passwordHasher.HashPassword(
                        officer,
                        dto.Password
                    );

                await _context.SaveChangesAsync();
            }

            return Map(officer);
        }

        // UPDATE OFFICER

        public async Task<bool> UpdateAsync(
            int id, UpdateOfficerDto dto)
        {
            var officer = await _context.Officers.FindAsync(id);

            if (officer == null)
            {
                return false;
            }

            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _context.Officers.AnyAsync(
                o => o.Email.ToLower() == email
                && o.OfficerId != id))
            {
                throw new InvalidOperationException(
                    "Officer email already exists.");
            }

            officer.FullName = dto.FullName.Trim();
            officer.Email = email;
            officer.PhoneNumber = dto.PhoneNumber;
            officer.Department = dto.Department;
            officer.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE OFFICER

        public async Task<bool> DeleteAsync(int id)
        {
            var officer = await _context.Officers.FindAsync(id);

            if (officer == null)
            {
                return false;
            }

            bool hasRecords =
                await _context.SupplyRequestReviews
                    .AnyAsync(r => r.OfficerId == id)

                || await _context.QuotationReviews
                    .AnyAsync(r => r.OfficerId == id)

                || await _context.OfficerActivityLogs
                    .AnyAsync(r => r.OfficerId == id);

            if (hasRecords)
            {
                throw new InvalidOperationException(
                    "Cannot delete an officer with existing review or activity records.");
            }

            _context.Officers.Remove(officer);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
