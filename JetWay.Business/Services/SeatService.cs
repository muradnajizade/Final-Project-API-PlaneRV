using JetWay.Business.Services.Interfaces;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using JetWay.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class SeatService : ISeatService
    {
        private readonly AppDbContext _context;

        public SeatService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SeatMapDto?> GetSeatMapAsync(int flightId, DateOnly date)
        {
            Flight? flight = await _context.Flights.FindAsync(flightId);

            if (flight == null)
            {
                return null;
            }

            List<string> blocked = await _context.BlockedSeats
                .Where(b => b.FlightId == flightId)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            List<string> occupied = await _context.Passengers
                .Where(p => p.Booking.FlightId == flightId
                    && p.Booking.FlightDate == date
                    && p.Booking.Status != BookingStatus.Cancelled
                    && p.SeatNumber != "")
                .Select(p => p.SeatNumber)
                .ToListAsync();

            return new SeatMapDto
            {
                FlightId = flightId,
                Date = date,
                PreferredSeatFee = flight.PreferredSeatFee,
                LegroomSeatFee = flight.LegroomSeatFee,
                BlockedSeats = blocked,
                OccupiedSeats = occupied
            };
        }
    }
}
