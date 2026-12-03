using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriConnectAdmin.Data;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectAdmin.Services
{
    public class AdminService : IAdminService
    {
        private readonly AdminDbContext _context;

        private readonly PasswordHasher<Admin> _passwordHasher
            = new PasswordHasher<Admin>();


        // CONSTRUCTOR

        public AdminService(AdminDbContext context)
        {
            _context = context;
        }


        // MAP ADMIN RESPONSE

        private static AdminResponseDto Map(Admin admin)
        {
            return new AdminResponseDto
            {
                AdminId = admin.AdminId,

                FullName = admin.FullName,

                Email = admin.Email,

                PhoneNumber = admin.PhoneNumber,

                IsActive = admin.IsActive,

                CreatedAt = admin.CreatedAt
            };
        }


        // GET ALL ADMINS

        public async Task<IEnumerable<AdminResponseDto>>
            GetAllAsync()
        {
            return await _context.Admins
                .AsNoTracking()
                .Select(a => new AdminResponseDto
                {
                    AdminId = a.AdminId,

                    FullName = a.FullName,

                    Email = a.Email,

                    PhoneNumber = a.PhoneNumber,

                    IsActive = a.IsActive,

                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }


        // GET ADMIN BY ID

        public async Task<AdminResponseDto?>
            GetByIdAsync(int id)
        {
            var admin = await _context.Admins
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    a => a.AdminId == id);

            if (admin == null)
            {
                return null;
            }

            return Map(admin);
        }


        // CREATE ADMIN RECORD

        public async Task<AdminResponseDto>
            CreateAsync(CreateAdminDto dto)
        {
            var email = dto.Email
                .Trim()
                .ToLowerInvariant();

            bool emailExists =
                await _context.Admins.AnyAsync(
                    a => a.Email.ToLower() == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An admin with this email already exists.");
            }

            var admin = new Admin
            {
                FullName = dto.FullName.Trim(),

                Email = email,

                PhoneNumber = dto.PhoneNumber.Trim(),

                IsActive = true,

                CreatedAt = DateTime.UtcNow
            };

            _context.Admins.Add(admin);

            await _context.SaveChangesAsync();

            return Map(admin);
        }


        // CREATE ADMIN ACCOUNT WITH PASSWORD

        public async Task<AdminResponseDto>
            CreateAccountAsync(CreateAdminAccountDto dto)
        {
            var email = dto.Email
                .Trim()
                .ToLowerInvariant();

            bool emailExists =
                await _context.Admins.AnyAsync(
                    a => a.Email.ToLower() == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An admin with this email already exists.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password)
                || dto.Password.Length < 8)
            {
                throw new InvalidOperationException(
                    "Password must contain at least 8 characters.");
            }

            var admin = new Admin
            {
                FullName = dto.FullName.Trim(),

                Email = email,

                PhoneNumber = dto.PhoneNumber.Trim(),

                IsActive = true,

                CreatedAt = DateTime.UtcNow
            };


            // HASH PASSWORD

            admin.PasswordHash =
                _passwordHasher.HashPassword(
                    admin,
                    dto.Password);


            // SAVE ADMIN ACCOUNT

            _context.Admins.Add(admin);

            await _context.SaveChangesAsync();

            return Map(admin);
        }


        // ADMIN LOGIN

        public async Task<AdminResponseDto?>
            LoginAsync(LoginAdminDto dto)
        {
            var email = dto.Email
                .Trim()
                .ToLowerInvariant();


            // FIND ADMIN BY EMAIL

            var admin = await _context.Admins
                .FirstOrDefaultAsync(
                    a => a.Email.ToLower() == email);


            // VALIDATE ADMIN ACCOUNT

            if (admin == null)
            {
                return null;
            }

            if (!admin.IsActive)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(
                admin.PasswordHash))
            {
                return null;
            }


            // VERIFY PASSWORD

            var result =
                _passwordHasher.VerifyHashedPassword(
                    admin,
                    admin.PasswordHash,
                    dto.Password);


            // INVALID PASSWORD

            if (result ==
                PasswordVerificationResult.Failed)
            {
                return null;
            }


            // UPDATE PASSWORD HASH IF REQUIRED

            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                admin.PasswordHash =
                    _passwordHasher.HashPassword(
                        admin,
                        dto.Password);

                await _context.SaveChangesAsync();
            }


            // LOGIN SUCCESSFUL

            return Map(admin);
        }


        // UPDATE ADMIN

        public async Task<bool>
            UpdateAsync(int id, UpdateAdminDto dto)
        {
            var admin =
                await _context.Admins.FindAsync(id);

            if (admin == null)
            {
                return false;
            }

            var email = dto.Email
                .Trim()
                .ToLowerInvariant();


            // CHECK DUPLICATE EMAIL

            bool emailExists =
                await _context.Admins.AnyAsync(
                    a => a.Email.ToLower() == email
                    && a.AdminId != id);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Another admin already uses this email.");
            }

            admin.FullName = dto.FullName.Trim();

            admin.Email = email;

            admin.PhoneNumber = dto.PhoneNumber.Trim();

            admin.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }


        // DELETE ADMIN

        public async Task<bool> DeleteAsync(int id)
        {
            var admin =
                await _context.Admins.FindAsync(id);

            if (admin == null)
            {
                return false;
            }


            // CHECK RELATED ANNOUNCEMENTS

            bool hasAnnouncements =
                await _context.SystemAnnouncements
                    .AnyAsync(a => a.AdminId == id);

            if (hasAnnouncements)
            {
                throw new InvalidOperationException(
                    "Cannot delete an admin with announcements.");
            }

            _context.Admins.Remove(admin);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
