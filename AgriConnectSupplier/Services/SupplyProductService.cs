
using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectSupplier.Services
{
    public class SupplyProductService : ISupplyProductService
    {
        private readonly SupplierDbContext _db;

        public SupplyProductService(SupplierDbContext db)
        {
            _db = db;
        }

        private static SupplyProductResponseDto Map(
            SupplyProduct p) => new()
        {
            SupplyProductId = p.SupplyProductId,
            SupplierId = p.SupplierId,
            ProductName = p.ProductName,
            Category = p.Category,
            StockQuantity = p.StockQuantity,
            UnitPrice = p.UnitPrice,
            Unit = p.Unit,
            IsAvailable = p.IsAvailable
        };

        // Existing CRUD methods

        public async Task<IEnumerable<SupplyProductResponseDto>>
            GetAllAsync()
        {
            var products = await _db.SupplyProducts
                .AsNoTracking()
                .ToListAsync();

            return products.Select(Map);
        }

        public async Task<SupplyProductResponseDto?>
            GetByIdAsync(int id)
        {
            var product = await _db.SupplyProducts
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.SupplyProductId == id);

            return product == null ? null : Map(product);
        }

        public async Task<SupplyProductResponseDto> CreateAsync(
            CreateSupplyProductDto dto)
        {
            if (!await _db.Suppliers.AnyAsync(
                s => s.SupplierId == dto.SupplierId))
            {
                throw new ArgumentException(
                    "Supplier not found.");
            }

            var product = new SupplyProduct
            {
                SupplierId = dto.SupplierId,
                ProductName = dto.ProductName,
                Category = dto.Category,
                StockQuantity = dto.StockQuantity,
                UnitPrice = dto.UnitPrice,
                Unit = dto.Unit,
                IsAvailable = dto.IsAvailable
            };

            _db.SupplyProducts.Add(product);
            await _db.SaveChangesAsync();

            return Map(product);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplyProductDto dto)
        {
            var product = await _db.SupplyProducts
                .FindAsync(id);

            if (product == null)
                return false;

            product.ProductName = dto.ProductName;
            product.Category = dto.Category;
            product.StockQuantity = dto.StockQuantity;
            product.UnitPrice = dto.UnitPrice;
            product.Unit = dto.Unit;
            product.IsAvailable = dto.IsAvailable;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _db.SupplyProducts
                .FindAsync(id);

            if (product == null)
                return false;

            _db.SupplyProducts.Remove(product);
            await _db.SaveChangesAsync();

            return true;
        }

        // =====================================
        // Secure Supplier Product Methods
        // =====================================

        // Get products belonging to one supplier
        public async Task<IEnumerable<SupplyProductResponseDto>>
            GetBySupplierIdAsync(int supplierId)
        {
            var products = await _db.SupplyProducts
                .AsNoTracking()
                .Where(p => p.SupplierId == supplierId)
                .ToListAsync();

            return products.Select(Map);
        }

        // Get a product only if it belongs
        // to the authenticated supplier
        public async Task<SupplyProductResponseDto?>
            GetOwnedProductAsync(
                int productId,
                int supplierId)
        {
            var product = await _db.SupplyProducts
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.SupplyProductId == productId &&
                    p.SupplierId == supplierId);

            return product == null ? null : Map(product);
        }

        // Create product for authenticated supplier
        public async Task<SupplyProductResponseDto>
            CreateForSupplierAsync(
                int supplierId,
                CreateSupplyProductDto dto)
        {
            if (!await _db.Suppliers.AnyAsync(
                s => s.SupplierId == supplierId))
            {
                throw new ArgumentException(
                    "Supplier not found.");
            }

            var product = new SupplyProduct
            {
                SupplierId = supplierId,
                ProductName = dto.ProductName,
                Category = dto.Category,
                StockQuantity = dto.StockQuantity,
                UnitPrice = dto.UnitPrice,
                Unit = dto.Unit,
                IsAvailable = dto.IsAvailable
            };

            _db.SupplyProducts.Add(product);
            await _db.SaveChangesAsync();

            return Map(product);
        }

        // Update only an owned product
        public async Task<bool> UpdateOwnedProductAsync(
            int productId,
            int supplierId,
            UpdateSupplyProductDto dto)
        {
            var product = await _db.SupplyProducts
                .FirstOrDefaultAsync(p =>
                    p.SupplyProductId == productId &&
                    p.SupplierId == supplierId);

            if (product == null)
                return false;

            product.ProductName = dto.ProductName;
            product.Category = dto.Category;
            product.StockQuantity = dto.StockQuantity;
            product.UnitPrice = dto.UnitPrice;
            product.Unit = dto.Unit;
            product.IsAvailable = dto.IsAvailable;

            await _db.SaveChangesAsync();
            return true;
        }

        // Delete only an owned product
        public async Task<bool> DeleteOwnedProductAsync(
            int productId,
            int supplierId)
        {
            var product = await _db.SupplyProducts
                .FirstOrDefaultAsync(p =>
                    p.SupplyProductId == productId &&
                    p.SupplierId == supplierId);

            if (product == null)
                return false;

            _db.SupplyProducts.Remove(product);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
