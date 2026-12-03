
using AgriConnectFarmer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectFarmer.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(
            DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<SupplyRequest> SupplyRequests { get; set; }
        public DbSet<CropListing> CropListings { get; set; }
        public DbSet<FarmerOrder> FarmerOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique farmer email
            modelBuilder.Entity<Farmer>()
                .HasIndex(f => f.Email)
                .IsUnique();

            // Crop quantity precision
            modelBuilder.Entity<CropListing>()
                .Property(c => c.Quantity)
                .HasPrecision(18, 2);

            // Crop price precision
            modelBuilder.Entity<CropListing>()
                .Property(c => c.PricePerUnit)
                .HasPrecision(18, 2);

            // Order quantity precision
            modelBuilder.Entity<FarmerOrder>()
                .Property(o => o.Quantity)
                .HasPrecision(18, 2);

            // Order amount precision
            modelBuilder.Entity<FarmerOrder>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // Configure CropListing relationship
            modelBuilder.Entity<FarmerOrder>()
                .HasOne(o => o.CropListing)
                .WithMany()
                .HasForeignKey(o => o.CropListingId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
