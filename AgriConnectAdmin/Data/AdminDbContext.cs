
using AgriConnectAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectAdmin.Data
{
    public class AdminDbContext : DbContext
    {
        public AdminDbContext(
            DbContextOptions<AdminDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins => Set<Admin>();

        public DbSet<SystemUser> SystemUsers
            => Set<SystemUser>();

        public DbSet<UserActivityLog> UserActivityLogs
            => Set<UserActivityLog>();

        public DbSet<SystemAnnouncement> SystemAnnouncements
            => Set<SystemAnnouncement>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            modelBuilder.Entity<SystemUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<UserActivityLog>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SystemAnnouncement>()
                .HasOne(a => a.Admin)
                .WithMany()
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
