using Microsoft.EntityFrameworkCore;
using ServiceProvider.Entities;
using System.Collections.Generic;
namespace ServiceProvider.Context
{
    public class ServiceDbContext : DbContext
    {
        public ServiceDbContext(DbContextOptions<ServiceDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<PaymentRecord> PaymentRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //  Prevent EF from trying to recreate existing tables
           // modelBuilder.Entity<User>().ToTable("Users", t => t.ExcludeFromMigrations());
            //modelBuilder.Entity<RefreshToken>().ToTable("RefreshTokens", t => t.ExcludeFromMigrations());

            // USER → REFRESH TOKENS
            modelBuilder.Entity<User>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // USER → OFFERS
            modelBuilder.Entity<User>()
                .HasMany(u => u.Offers)
                .WithOne(o => o.Provider)
                .HasForeignKey(o => o.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            // CATEGORY → OFFERS
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Offers)
                .WithOne(o => o.Category)
                .HasForeignKey(o => o.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // OFFER → BOOKINGS
            modelBuilder.Entity<Offer>()
                .HasMany(o => o.Bookings)
                .WithOne(b => b.Offer)
                .HasForeignKey(b => b.OfferId)
                .OnDelete(DeleteBehavior.Restrict);

            // BOOKING → CUSTOMER (NO CASCADE)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany()
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            // BOOKING → PROVIDER (NO CASCADE)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Provider)
                .WithMany()
                .HasForeignKey(b => b.ProviderId)
                .OnDelete(DeleteBehavior.NoAction);

            // REVIEW → BOOKING (ONE-TO-ONE)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne()
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // REVIEW → CUSTOMER (NO CASCADE)
            modelBuilder.Entity<Review>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // REVIEW → PROVIDER (NO CASCADE)
            modelBuilder.Entity<Review>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            // PAYMENT RECORD → BOOKING
            modelBuilder.Entity<PaymentRecord>()
                .HasOne(p => p.Booking)
                .WithMany()
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Precision setup for decimal columns
            modelBuilder.Entity<Offer>().Property(o => o.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<PaymentRecord>().Property(p => p.Amount).HasPrecision(18, 2);
        }

    }
}
