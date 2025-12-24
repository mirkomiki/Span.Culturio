using Microsoft.EntityFrameworkCore;
using Span.Culturio.Api.Entities;

namespace Span.Culturio.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CultureObject> CultureObjects { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackageCultureObject> PackageCultureObjects { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Visit> Visits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PackageCultureObject>()
                .HasKey(p => new { p.PackageId, p.CultureObjectId });

            modelBuilder.Entity<Subscription>()
                .Property(s => s.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Subscription>()
                .Property(s => s.State)
                .HasMaxLength(20);

            // Decimal precision fixes
            modelBuilder.Entity<Subscription>()
                .Property(s => s.RecordedVisits)
                .HasPrecision(18, 2);
        }
    }
}
