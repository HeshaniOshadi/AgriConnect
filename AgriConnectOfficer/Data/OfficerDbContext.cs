
using AgriConnectOfficer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Data
{
    public class OfficerDbContext : DbContext
    {
        public OfficerDbContext(
            DbContextOptions<OfficerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Officer> Officers => Set<Officer>();

        public DbSet<SupplyRequestReview> SupplyRequestReviews
            => Set<SupplyRequestReview>();

        public DbSet<QuotationReview> QuotationReviews
            => Set<QuotationReview>();

        public DbSet<OfficerActivityLog> OfficerActivityLogs
            => Set<OfficerActivityLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Officer>()
                .HasIndex(o => o.Email)
                .IsUnique();

            modelBuilder.Entity<SupplyRequestReview>()
                .HasOne(r => r.Officer)
                .WithMany()
                .HasForeignKey(r => r.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuotationReview>()
                .HasOne(r => r.Officer)
                .WithMany()
                .HasForeignKey(r => r.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OfficerActivityLog>()
                .HasOne(l => l.Officer)
                .WithMany()
                .HasForeignKey(l => l.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
