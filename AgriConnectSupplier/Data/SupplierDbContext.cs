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
        public DbSet<SupplyProduct> SupplyProducts => Set<SupplyProduct>();
        public DbSet<SupplierQuotation> SupplierQuotations => Set<SupplierQuotation>();
        public DbSet<SupplierOrder> SupplierOrders => Set<SupplierOrder>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Supplier>()
                .HasIndex(s => s.Email)
                .IsUnique();

            modelBuilder.Entity<SupplyProduct>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplyProduct>()
                .HasOne(p => p.Supplier)
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupplierQuotation>()
                .HasOne(q => q.Supplier)
                .WithMany()
                .HasForeignKey(q => q.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupplierOrder>()
                .HasOne(o => o.Supplier)
                .WithMany()
                .HasForeignKey(o => o.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
