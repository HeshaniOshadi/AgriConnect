
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectSupplier.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly SupplierDbContext _db;

        public SupplierService(SupplierDbContext db)
        {
            _db = db;
        }

        // Map supplier to response DTO
        private static SupplierResponseDto Map(Supplier s) => new()
        {
            SupplierId = s.SupplierId,
            SupplierName = s.SupplierName,
            Email = s.Email,
            PhoneNumber = s.PhoneNumber,
            Region = s.Region,
            Address = s.Address,
            RegisteredAt = s.RegisteredAt
        };

        // Get all suppliers
        public async Task<IEnumerable<SupplierResponseDto>> GetAllAsync()
        {
            var suppliers = await _db.Suppliers
                .AsNoTracking()
                .ToListAsync();

            return suppliers.Select(Map);
        }

        // Get supplier by ID
        public async Task<SupplierResponseDto?> GetByIdAsync(int id)
        {
            var supplier = await _db.Suppliers.FindAsync(id);

            return supplier == null ? null : Map(supplier);
        }

        // Existing supplier CRUD creation
        public async Task<SupplierResponseDto> CreateAsync(
            CreateSupplierDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _db.Suppliers.AnyAsync(
                s => s.Email.ToLower() == email))
            {
                throw new ArgumentException(
                    "Supplier email already exists.");
            }

            var supplier = new Supplier
            {
                SupplierName = dto.SupplierName,
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                Region = dto.Region,
                Address = dto.Address,
                RegisteredAt = DateTime.UtcNow
            };

            _db.Suppliers.Add(supplier);
            await _db.SaveChangesAsync();

            return Map(supplier);
        }

        // Register supplier with hashed password
        public async Task<SupplierResponseDto> RegisterAsync(
            RegisterSupplierDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _db.Suppliers.AnyAsync(
                s => s.Email.ToLower() == email))
            {
                throw new ArgumentException(
                    "Supplier email already exists.");
            }

            var supplier = new Supplier
            {
                SupplierName = dto.SupplierName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                Region = dto.Region,
                Address = dto.Address,
                RegisteredAt = DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<Supplier>();

            supplier.PasswordHash = passwordHasher.HashPassword(
                supplier,
                dto.Password
            );

            _db.Suppliers.Add(supplier);
            await _db.SaveChangesAsync();

            // Temporary diagnostic test
            await _db.Entry(supplier).ReloadAsync();

            var verificationResult =
                passwordHasher.VerifyHashedPassword(
                    supplier,
                    supplier.PasswordHash!,
                    dto.Password
                );

            Console.WriteLine(
                $"REGISTER DEBUG: Password verification after saving: {verificationResult}"
            );

            return Map(supplier);
        }

        // Login supplier
        public async Task<SupplierResponseDto?> LoginAsync(
            LoginSupplierDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var supplier = await _db.Suppliers
                .FirstOrDefaultAsync(
                    s => s.Email.ToLower() == email);

            if (supplier == null)
            {
                Console.WriteLine("DEBUG: Supplier not found.");
                return null;
            }

            if (string.IsNullOrWhiteSpace(supplier.PasswordHash))
            {
                Console.WriteLine("DEBUG: Password hash missing.");
                return null;
            }

            var passwordHasher = new PasswordHasher<Supplier>();

            var result = passwordHasher.VerifyHashedPassword(
                supplier,
                supplier.PasswordHash,
                dto.Password
            );

            Console.WriteLine(
                $"DEBUG: Password verification result: {result}");

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                supplier.PasswordHash = passwordHasher.HashPassword(
                    supplier,
                    dto.Password
                );

                await _db.SaveChangesAsync();
            }

            return Map(supplier);
        }

        // Update supplier details
        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplierDto dto)
        {
            var supplier = await _db.Suppliers.FindAsync(id);

            if (supplier == null)
                return false;

            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _db.Suppliers.AnyAsync(s =>
                s.Email.ToLower() == email &&
                s.SupplierId != id))
            {
                throw new ArgumentException(
                    "Supplier email already exists.");
            }

            supplier.SupplierName = dto.SupplierName;
            supplier.Email = email;
            supplier.PhoneNumber = dto.PhoneNumber;
            supplier.Region = dto.Region;
            supplier.Address = dto.Address;

            await _db.SaveChangesAsync();

            return true;
        }

        // Delete supplier
        public async Task<bool> DeleteAsync(int id)
        {
            var supplier = await _db.Suppliers.FindAsync(id);

            if (supplier == null)
                return false;

            if (await _db.SupplyProducts.AnyAsync(
                    p => p.SupplierId == id)
                || await _db.SupplierQuotations.AnyAsync(
                    q => q.SupplierId == id)
                || await _db.SupplierOrders.AnyAsync(
                    o => o.SupplierId == id))
            {
                throw new InvalidOperationException(
                    "Supplier has related records.");
            }

            _db.Suppliers.Remove(supplier);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
