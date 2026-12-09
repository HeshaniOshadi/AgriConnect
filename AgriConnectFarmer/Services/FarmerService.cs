using AgriConnectFarmer.Data;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectFarmer.Services
{
    public class FarmerService : IFarmerService
    {
        private readonly FarmerDbContext _context;

        public FarmerService(FarmerDbContext context)
        {
            _context = context;
        }

        // GET: All farmers
        public async Task<IEnumerable<FarmerResponseDto>> GetAllFarmersAsync()
        {
            return await _context.Farmers
                .AsNoTracking()
                .Select(f => new FarmerResponseDto
                {
                    FarmerId = f.FarmerId,
                    FullName = f.FullName,
                    Email = f.Email,
                    PhoneNumber = f.PhoneNumber,
                    Address = f.Address,
                    RegisteredAt = f.RegisteredAt
                })
                .ToListAsync();
        }

        // GET: Farmer by ID
        public async Task<FarmerResponseDto?> GetFarmerByIdAsync(int id)
        {
            return await _context.Farmers
                .AsNoTracking()
                .Where(f => f.FarmerId == id)
                .Select(f => new FarmerResponseDto
                {
                    FarmerId = f.FarmerId,
                    FullName = f.FullName,
                    Email = f.Email,
                    PhoneNumber = f.PhoneNumber,
                    Address = f.Address,
                    RegisteredAt = f.RegisteredAt
                })
                .FirstOrDefaultAsync();
        }

        // POST: Register a farmer
        public async Task<FarmerResponseDto> CreateFarmerAsync(
            CreateFarmerDto dto)
        {
            var farmer = new Farmer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                RegisteredAt = DateTime.UtcNow
            };

            // Securely hash the password
            var passwordHasher = new PasswordHasher<Farmer>();

            farmer.PasswordHash = passwordHasher.HashPassword(
                farmer,
                dto.Password
            );

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            return new FarmerResponseDto
            {
                FarmerId = farmer.FarmerId,
                FullName = farmer.FullName,
                Email = farmer.Email,
                PhoneNumber = farmer.PhoneNumber,
                Address = farmer.Address,
                RegisteredAt = farmer.RegisteredAt
            };
        }

        // PUT: Update farmer
        public async Task<bool> UpdateFarmerAsync(
            int id,
            UpdateFarmerDto dto)
        {
            var farmer = await _context.Farmers.FindAsync(id);

            if (farmer == null)
            {
                return false;
            }

            farmer.FullName = dto.FullName;
            farmer.Email = dto.Email;
            farmer.PhoneNumber = dto.PhoneNumber;
            farmer.Address = dto.Address;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE: Remove farmer
        public async Task<bool> DeleteFarmerAsync(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);

            if (farmer == null)
            {
                return false;
            }

            _context.Farmers.Remove(farmer);
            await _context.SaveChangesAsync();

            return true;
        }

        // LOGIN: Validate farmer email and password
        public async Task<FarmerResponseDto?> ValidateFarmerLoginAsync(
            FarmerLoginDto dto)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Email == dto.Email);

            if (farmer == null ||
                string.IsNullOrEmpty(farmer.PasswordHash))
            {
                Console.WriteLine(
                    "Login failed: Farmer not found or password hash missing."
                );

                return null;
            }

            // Verify entered password against stored hash
            var passwordHasher = new PasswordHasher<Farmer>();

            var result = passwordHasher.VerifyHashedPassword(
                farmer,
                farmer.PasswordHash,
                dto.Password
            );

            // Temporary diagnostic message
            Console.WriteLine(
                $"Password verification result: {result}"
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            // Return farmer details without password hash
            return new FarmerResponseDto
            {
                FarmerId = farmer.FarmerId,
                FullName = farmer.FullName,
                Email = farmer.Email,
                PhoneNumber = farmer.PhoneNumber,
                Address = farmer.Address,
                RegisteredAt = farmer.RegisteredAt
            };
        }
    }
}
