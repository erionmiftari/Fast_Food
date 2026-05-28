using Airbnb.Models;
using Microsoft.EntityFrameworkCore;

namespace Airbnb.Data
{
    public class AirbnbDbContext : DbContext
    {
        public AirbnbDbContext(DbContextOptions<AirbnbDbContext> options)
            : base(options)
        {
        }

        public DbSet<Listing> Listings => Set<Listing>();
        public DbSet<ListingImage> ListingImages => Set<ListingImage>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Booking> Bookings => Set<Booking>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Listing>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(x => x.City)
                    .IsRequired()
                    .HasMaxLength(120);
                entity.Property(x => x.Description)
                    .IsRequired()
                    .HasMaxLength(2000);
                entity.Property(x => x.CreatedAtUtc)
                    .IsRequired();
                entity.Property(x => x.UpdatedAtUtc)
                    .IsRequired();
                entity.HasMany(x => x.Images)
                    .WithOne(x => x.Listing)
                    .HasForeignKey(x => x.ListingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ListingImage>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.FileName)
                    .IsRequired()
                    .HasMaxLength(260);
                entity.Property(x => x.Url)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.Property(x => x.ContentType)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(x => x.CreatedAtUtc)
                    .IsRequired();
                entity.HasIndex(x => x.ListingId);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Username)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(x => x.Password)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.HasIndex(x => x.Username)
                    .IsUnique();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(x => x.Id);
            });
        }
    }
}
