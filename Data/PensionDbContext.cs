using Microsoft.EntityFrameworkCore;
using PensionBooking.Models;

namespace PensionBooking.Data;

public class PensionDbContext(DbContextOptions<PensionDbContext> options) : DbContext(options)
{
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<RoomType>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.Property(x => x.PricePerNight).HasPrecision(10, 2);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_RoomType_Capacity", "Capacity BETWEEN 1 AND 10");
                t.HasCheckConstraint("CK_RoomType_Price", "PricePerNight > 0");
            });
        });
        b.Entity<Room>(e =>
        {
            e.HasIndex(x => x.Number).IsUnique();
            e.HasOne(x => x.RoomType)
                .WithMany(x => x.Rooms)
                .HasForeignKey(x => x.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Guest>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(254);
        });
        b.Entity<Booking>(e =>
        {
            e.Property(x => x.TotalPrice).HasPrecision(12, 2);
            e.HasOne(x => x.Guest)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Room)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Booking_Dates", "CheckOut > CheckIn");
                t.HasCheckConstraint("CK_Booking_Guests", "NumberOfGuests >= 1");
                t.HasCheckConstraint("CK_Booking_Price", "TotalPrice >= 0");
            });
        });
        b.Entity<Review>(e =>
        {
            e.HasIndex(x => x.BookingId).IsUnique();
            e.Property(x => x.Comment).HasMaxLength(2000);
            e.HasOne(x => x.Booking)
                .WithOne(x => x.Review)
                .HasForeignKey<Review>(x => x.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5"));
        });
    }
}
