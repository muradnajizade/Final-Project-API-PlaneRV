using JetWay.DataAccess.Seed;
using JetWay.Entities;
using Microsoft.EntityFrameworkCore;

namespace JetWay.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Airport> Airports { get; set; } = null!;
        public DbSet<Route> Routes { get; set; } = null!;
        public DbSet<Flight> Flights { get; set; } = null!;
        public DbSet<Schedule> Schedules { get; set; } = null!;
        public DbSet<BlockedSeat> BlockedSeats { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Passenger> Passengers { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airport>().HasIndex(a => a.Code).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Booking>().HasIndex(b => b.Pnr).IsUnique();

            modelBuilder.Entity<Route>()
                .HasOne(r => r.DepartureAirport)
                .WithMany()
                .HasForeignKey(r => r.DepartureAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Route>()
                .HasOne(r => r.ArrivalAirport)
                .WithMany()
                .HasForeignKey(r => r.ArrivalAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Route)
                .WithMany()
                .HasForeignKey(f => f.RouteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Flight)
                .WithMany()
                .HasForeignKey(b => b.FlightId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId);

            modelBuilder.Entity<Flight>().Property(f => f.BasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<Flight>().Property(f => f.PreferredSeatFee).HasPrecision(18, 2);
            modelBuilder.Entity<Flight>().Property(f => f.LegroomSeatFee).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Passenger>().Property(p => p.SeatFee).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);

            modelBuilder.Entity<Airport>().HasData(SeedData.GetAirports());
            modelBuilder.Entity<Route>().HasData(SeedData.GetRoutes());
            modelBuilder.Entity<Flight>().HasData(SeedData.GetFlights());
            modelBuilder.Entity<Schedule>().HasData(SeedData.GetSchedules());
        }
    }
}
