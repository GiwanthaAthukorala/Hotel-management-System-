using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Data
{
     public class ApplicationDbContext : DbContext
     {
          public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
              : base(options)
          {
          }

          public DbSet<Room> Rooms { get; set; }
          public DbSet<Guest> Guests { get; set; }
          public DbSet<Booking> Bookings { get; set; }

          protected override void OnModelCreating(ModelBuilder modelBuilder)
          {
               base.OnModelCreating(modelBuilder);

               // Room configuration
               modelBuilder.Entity<Room>(entity =>
               {
                    entity.HasKey(e => e.RoomId);
                    entity.Property(e => e.RoomNumber).IsRequired().HasMaxLength(10);
                    entity.Property(e => e.RoomType).IsRequired().HasMaxLength(50);
                    entity.Property(e => e.PricePerNight).HasColumnType("decimal(10,2)");
                    entity.HasIndex(e => e.RoomNumber).IsUnique();
               });

               // Guest configuration
               modelBuilder.Entity<Guest>(entity =>
               {
                    entity.HasKey(e => e.GuestId);
                    entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                    entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                    entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                    entity.HasIndex(e => e.Email).IsUnique();
               });

               // Booking configuration
               modelBuilder.Entity<Booking>(entity =>
               {
                    entity.HasKey(e => e.BookingId);
                    entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
                    entity.Property(e => e.Status).HasMaxLength(20);

                    // Relationships
                    entity.HasOne(b => b.Guest)
                     .WithMany()
                     .HasForeignKey(b => b.GuestId)
                     .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(b => b.Room)
                     .WithMany()
                     .HasForeignKey(b => b.RoomId)
                     .OnDelete(DeleteBehavior.Restrict);
               });
          }
     }
}