using JetWay.Business.Services.Interfaces;
using System.Text.RegularExpressions;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class AdminFlightService : IAdminFlightService
    {
        private readonly AppDbContext _context;

        public AdminFlightService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminFlightDto>> GetAllAsync()
        {
            List<Flight> flights = await GetQuery().OrderBy(f => f.Id).ToListAsync();

            return flights.Select(CreateDto).ToList();
        }

        public async Task<AdminFlightDto?> GetByIdAsync(int id)
        {
            Flight? flight = await GetQuery().FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return null;
            }

            return CreateDto(flight);
        }

        public async Task<(AdminFlightDto? Flight, string? Error)> CreateAsync(FlightInputDto dto)
        {
            string? error = await ValidateAsync(dto, 0);

            if (error != null)
            {
                return (null, error);
            }

            Flight flight = new Flight();
            FillFlight(flight, dto);

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(flight.Id), null);
        }

        public async Task<(AdminFlightDto? Flight, string? Error)> UpdateAsync(int id, FlightInputDto dto)
        {
            Flight? flight = await _context.Flights.FindAsync(id);

            if (flight == null)
            {
                return (null, "Flight was not found.");
            }

            string? error = await ValidateAsync(dto, id);

            if (error != null)
            {
                return (null, error);
            }

            FillFlight(flight, dto);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(id), null);
        }

        public async Task<string?> DeleteAsync(int id)
        {
            Flight? flight = await _context.Flights
                .Include(f => f.Schedules)
                .Include(f => f.BlockedSeats)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return "Flight was not found.";
            }

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.FlightId == id);

            if (hasBookings)
            {
                return "This flight has bookings. Cancel it instead of deleting.";
            }

            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<(AdminFlightDto? Flight, string? Error)> SetBlockedSeatsAsync(int id, BlockedSeatsInputDto dto)
        {
            Flight? flight = await _context.Flights
                .Include(f => f.BlockedSeats)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return (null, "Flight was not found.");
            }

            Regex seatPattern = new Regex("^([1-9]|1[0-9]|2[0-8])[A-F]$");
            List<string> seats = new List<string>();

            foreach (string item in dto.Seats)
            {
                string seat = item.Trim().ToUpper();

                if (!seatPattern.IsMatch(seat))
                {
                    return (null, "Seat " + seat + " is not valid.");
                }

                if (!seats.Contains(seat))
                {
                    seats.Add(seat);
                }
            }

            _context.BlockedSeats.RemoveRange(flight.BlockedSeats);

            foreach (string seat in seats)
            {
                _context.BlockedSeats.Add(new BlockedSeat { FlightId = id, SeatNumber = seat });
            }

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(id), null);
        }

        private IQueryable<Flight> GetQuery()
        {
            return _context.Flights
                .Include(f => f.BlockedSeats)
                .Include(f => f.Route)
                    .ThenInclude(r => r.DepartureAirport)
                .Include(f => f.Route)
                    .ThenInclude(r => r.ArrivalAirport);
        }

        private async Task<string?> ValidateAsync(FlightInputDto dto, int currentId)
        {
            bool routeExists = await _context.Routes.AnyAsync(r => r.Id == dto.RouteId);

            if (!routeExists)
            {
                return "Route was not found.";
            }

            bool numberExists = await _context.Flights
                .AnyAsync(f => f.Id != currentId && f.Number == dto.Number.Trim().ToUpper());

            if (numberExists)
            {
                return "A flight with this number already exists.";
            }

            return null;
        }

        private static void FillFlight(Flight flight, FlightInputDto dto)
        {
            flight.Number = dto.Number.Trim().ToUpper();
            flight.Airline = dto.Airline.Trim();
            flight.Aircraft = dto.Aircraft.Trim();
            flight.BasePrice = dto.BasePrice;
            flight.PreferredSeatFee = dto.PreferredSeatFee;
            flight.LegroomSeatFee = dto.LegroomSeatFee;
            flight.Status = dto.Status;
            flight.RouteId = dto.RouteId;
        }

        private static AdminFlightDto CreateDto(Flight flight)
        {
            return new AdminFlightDto
            {
                Id = flight.Id,
                Number = flight.Number,
                Airline = flight.Airline,
                Aircraft = flight.Aircraft,
                BasePrice = flight.BasePrice,
                PreferredSeatFee = flight.PreferredSeatFee,
                LegroomSeatFee = flight.LegroomSeatFee,
                Status = flight.Status.ToString(),
                RouteId = flight.RouteId,
                FromCode = flight.Route.DepartureAirport.Code,
                ToCode = flight.Route.ArrivalAirport.Code,
                BlockedSeats = flight.BlockedSeats.Select(b => b.SeatNumber).OrderBy(s => s).ToList()
            };
        }
    }
}
