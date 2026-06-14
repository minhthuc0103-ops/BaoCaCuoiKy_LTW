using Microsoft.EntityFrameworkCore;
using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripMember> TripMembers { get; set; }
        public DbSet<Itinerary> Itineraries { get; set; }
        public DbSet<TripActivity> TripActivities { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseSplit> ExpenseSplits { get; set; }
        public DbSet<Debt> Debts { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        // --- Phần "Quản lý địa điểm tham quan" ---
        public DbSet<Place> Places { get; set; }
        public DbSet<TripPlace> TripPlaces { get; set; }

        // --- Hệ thống đăng ký tour ---
        public DbSet<TourPackage> TourPackages { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        // --- Ghép tour (matching) ---
        public DbSet<TourPost> TourPosts { get; set; }
        public DbSet<TourPostMember> TourPostMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bỏ qua class Activity hệ thống để tránh lỗi xung đột constructor
            modelBuilder.Ignore<System.Diagnostics.Activity>();

            // Đơn đăng ký gắn với 1 gói tour
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Package)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.PackageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Thành viên ghép tour gắn với 1 bài đăng
            modelBuilder.Entity<TourPostMember>()
                .HasOne(m => m.Post)
                .WithMany(p => p.Members)
                .HasForeignKey(m => m.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // TripPlace nối Trip và Place. Xóa Trip hoặc Place thì xóa luôn liên kết.
            modelBuilder.Entity<TripPlace>()
                .HasOne(tp => tp.Trip)
                .WithMany()
                .HasForeignKey(tp => tp.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TripPlace>()
                .HasOne(tp => tp.Place)
                .WithMany(p => p.TripPlaces)
                .HasForeignKey(tp => tp.PlaceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}