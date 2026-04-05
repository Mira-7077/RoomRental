


using KTMRoomRental.Models;
using Microsoft.EntityFrameworkCore;

namespace KTMRoomRental.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Preference> Preferences => Set<Preference>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<Message> Messages => Set<Message>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ROOM → LANDLORD
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Landlord)
                .WithMany()
                .HasForeignKey(r => r.LandlordId)
                .OnDelete(DeleteBehavior.Restrict);

            // BOOKING → ROOM
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany()
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // BOOKING → TENANT
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Tenant)
                .WithMany()
                .HasForeignKey(b => b.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            // PREFERENCE → USER
            modelBuilder.Entity<Preference>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UNIQUE EMAIL
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ⭐ CONTACTMESSAGE RELATIONS — FIXED

            // ContactMessage → Tenant
            modelBuilder.Entity<ContactMessage>()
                .HasOne(m => m.Tenant)
                .WithMany()
                .HasForeignKey(m => m.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            // ContactMessage → Landlord
            modelBuilder.Entity<ContactMessage>()
                .HasOne(m => m.Landlord)
                .WithMany()
                .HasForeignKey(m => m.LandlordId)
                .OnDelete(DeleteBehavior.Restrict);

            // ContactMessage → Room
            modelBuilder.Entity<ContactMessage>()
                .HasOne(m => m.Room)
                .WithMany()
                .HasForeignKey(m => m.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
