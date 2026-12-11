
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectSupplier.Data
{
    public class SupplierDbContext : DbContext
    {
        public SupplierDbContext(
            DbContextOptions<SupplierDbContext> options)
            : base(options)
        {
        }

        public DbSet<Supplier> Suppliers => Set<Supplier>();

        public DbSet<SupplyProduct> SupplyProducts
            => Set<SupplyProduct>();

        public DbSet<SupplierQuotation> SupplierQuotations
            => Set<SupplierQuotation>();

        public DbSet<SupplierOrder> SupplierOrders
            => Set<SupplierOrder>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UNIQUE SUPPLIER EMAIL

            modelBuilder.Entity<Supplier>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // STOCK QUANTITY PRECISION

            modelBuilder.Entity<SupplyProduct>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);

            // SUPPLIER - SUPPLY PRODUCT

            modelBuilder.Entity<SupplyProduct>()
                .HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // SUPPLIER - QUOTATION

            modelBuilder.Entity<SupplierQuotation>()
                .HasOne(q => q.Supplier)
                .WithMany()
                .HasForeignKey(q => q.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // SUPPLY PRODUCT - QUOTATION

            modelBuilder.Entity<SupplierQuotation>()
                .HasOne(q => q.SupplyProduct)
                .WithMany()
                .HasForeignKey(q => q.SupplyProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // PREVENT DUPLICATE SUPPLIER QUOTATIONS

            modelBuilder.Entity<SupplierQuotation>()
                .HasIndex(q => new
                {
                    q.SupplierId,
                    q.SupplyRequestId
                })
                .IsUnique();

            // SUPPLIER - ORDER

            modelBuilder.Entity<SupplierOrder>()
                .HasOne(o => o.Supplier)
                .WithMany()
                .HasForeignKey(o => o.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // QUOTATION - ORDER

            modelBuilder.Entity<SupplierOrder>()
                .HasOne(o => o.Quotation)
                .WithOne()
                .HasForeignKey<SupplierOrder>(
                    o => o.QuotationId)
                .OnDelete(DeleteBehavior.Restrict);

            // PREVENT DUPLICATE QUOTATION ORDERS

            modelBuilder.Entity<SupplierOrder>()
                .HasIndex(o => o.QuotationId)
                .IsUnique();

            // PREVENT DUPLICATE SUPPLY REQUEST ORDERS

            modelBuilder.Entity<SupplierOrder>()
                .HasIndex(o => o.SupplyRequestId)
                .IsUnique()
                .HasFilter("[SupplyRequestId] IS NOT NULL");

            // FARMER ORDER LOOKUP

            modelBuilder.Entity<SupplierOrder>()
                .HasIndex(o => o.FarmerId);
        }
    }
}
