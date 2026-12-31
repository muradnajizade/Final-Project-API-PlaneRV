using JetWay.Business.Services.Interfaces;
using System.Text.RegularExpressions;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using JetWay.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class BookingService : IBookingService
    {
        private const string PnrChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public BookingService(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<(BookingDto? Booking, string? Error)> CreateAsync(CreateBookingDto dto, int? userId)
        {
            Schedule? schedule = await _context.Schedules
                .Include(s => s.Flight)
                .FirstOrDefaultAsync(s => s.Id == dto.ScheduleId);

            if (schedule == null || !schedule.IsActive || schedule.Flight.Status != FlightStatus.Active)
            {
                return (null, "Flight schedule was not found.");
            }

            if (!IsScheduleValidOnDate(schedule, dto.FlightDate))
            {
                return (null, "The flight does not operate on this date.");
            }

            if (dto.Payment.CardLast4 == "0002")
            {
                return (null, "Payment was declined.");
            }

            string? passengerError = ValidatePassengers(dto.Passengers);

            if (passengerError != null)
            {
                return (null, passengerError);
            }

            Flight flight = schedule.Flight;

            List<string> takenSeats = await GetTakenSeatsAsync(flight.Id, dto.FlightDate);

            string? seatError = ValidateSeats(dto.Passengers, takenSeats);

            if (seatError != null)
            {
                return (null, seatError);
            }

            Booking booking = new Booking
            {
                Pnr = await GeneratePnrAsync(),
                FlightId = flight.Id,
                UserId = userId,
                FlightDate = dto.FlightDate,
                ContactEmail = dto.ContactEmail.Trim(),
                ContactPhone = dto.ContactPhone.Trim(),
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            };

            decimal total = 0;

            foreach (PassengerInputDto input in dto.Passengers)
            {
                decimal seatFee = GetSeatFee(flight, input.SeatNumber);

                booking.Passengers.Add(new Passenger
                {
                    FirstName = input.FirstName.Trim(),
                    LastName = input.LastName.Trim(),
                    Gender = input.Gender,
                    DateOfBirth = input.DateOfBirth,
                    Type = input.Type,
                    SeatNumber = input.SeatNumber.Trim().ToUpper(),
                    SeatFee = seatFee
                });

                total += GetFare(flight.BasePrice, input.Type) + seatFee;
            }

            booking.TotalAmount = total;

            booking.Payment = new Payment
            {
                CardBrand = dto.Payment.CardBrand,
                CardLast4 = dto.Payment.CardLast4,
                Amount = total,
                Status = PaymentStatus.Paid,
                PaidAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            BookingDto? result = await FindByPnrAsync(booking.Pnr);

            if (result != null)
            {
                await _emailService.SendBookingConfirmationAsync(result);
            }

            return (result, null);
        }

        public async Task<BookingDto?> FindAsync(string pnr, string lastName)
        {
            Booking? booking = await GetBookingQuery()
                .FirstOrDefaultAsync(b => b.Pnr == pnr.Trim().ToUpper());

            if (booking == null)
            {
                return null;
            }

            bool nameMatches = booking.Passengers
                .Any(p => p.LastName.ToLower() == lastName.Trim().ToLower());

            if (!nameMatches)
            {
                return null;
            }

            return CreateDto(booking);
        }

        public async Task<List<BookingDto>> GetAllAsync()
        {
            List<Booking> bookings = await GetBookingQuery()
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return bookings.Select(CreateDto).ToList();
        }

        public async Task<List<BookingDto>> GetByUserAsync(int userId)
        {
            List<Booking> bookings = await GetBookingQuery()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            List<BookingDto> result = new List<BookingDto>();

            foreach (Booking booking in bookings)
            {
                result.Add(CreateDto(booking));
            }

            return result;
        }

        public async Task<(BookingDto? Booking, string? Error)> CancelAsync(string pnr, string lastName, int? userId)
        {
            Booking? booking = await GetBookingQuery()
                .FirstOrDefaultAsync(b => b.Pnr == pnr.Trim().ToUpper());

            if (booking == null)
            {
                return (null, "Booking was not found.");
            }

            bool ownsBooking = userId != null && booking.UserId == userId;
            bool nameMatches = booking.Passengers
                .Any(p => p.LastName.ToLower() == lastName.Trim().ToLower());

            if (!ownsBooking && !nameMatches)
            {
                return (null, "Booking was not found.");
            }

            if (booking.Status == BookingStatus.Cancelled)
            {
                return (null, "Booking is already cancelled.");
            }

            booking.Status = BookingStatus.Cancelled;

            if (booking.Payment != null)
            {
                booking.Payment.Status = PaymentStatus.Refunded;
            }

            await _context.SaveChangesAsync();

            return (CreateDto(booking), null);
        }

        private async Task<BookingDto?> FindByPnrAsync(string pnr)
        {
            Booking? booking = await GetBookingQuery().FirstOrDefaultAsync(b => b.Pnr == pnr);

            if (booking == null)
            {
                return null;
            }

            return CreateDto(booking);
        }

        private IQueryable<Booking> GetBookingQuery()
        {
            return _context.Bookings
                .Include(b => b.Passengers)
                .Include(b => b.Payment)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.ArrivalAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Schedules);
        }

        private BookingDto CreateDto(Booking booking)
        {
            Flight flight = booking.Flight;
            Schedule? schedule = FindSchedule(flight, booking.FlightDate);

            BookingDto dto = new BookingDto
            {
                Id = booking.Id,
                Pnr = booking.Pnr,
                Status = booking.Status.ToString(),
                FlightNumber = flight.Number,
                Airline = flight.Airline,
                FromCode = flight.Route.DepartureAirport.Code,
                FromCity = flight.Route.DepartureAirport.City,
                ToCode = flight.Route.ArrivalAirport.Code,
                ToCity = flight.Route.ArrivalAirport.City,
                FlightDate = booking.FlightDate,
                DepartureTime = schedule?.DepartureTime ?? new TimeOnly(0, 0),
                ArrivalTime = schedule?.ArrivalTime ?? new TimeOnly(0, 0),
                ContactEmail = booking.ContactEmail,
                ContactPhone = booking.ContactPhone,
                TotalAmount = booking.TotalAmount,
                CardBrand = booking.Payment?.CardBrand ?? string.Empty,
                CardLast4 = booking.Payment?.CardLast4 ?? string.Empty,
                CreatedAt = booking.CreatedAt
            };

            foreach (Passenger passenger in booking.Passengers)
            {
                dto.Passengers.Add(new BookingPassengerDto
                {
                    FirstName = passenger.FirstName,
                    LastName = passenger.LastName,
                    Gender = passenger.Gender,
                    DateOfBirth = passenger.DateOfBirth,
                    Type = passenger.Type.ToString(),
                    SeatNumber = passenger.SeatNumber,
                    SeatFee = passenger.SeatFee
                });
            }

            return dto;
        }

        private static Schedule? FindSchedule(Flight flight, DateOnly date)
        {
            foreach (Schedule schedule in flight.Schedules)
            {
                if (IsScheduleValidOnDate(schedule, date))
                {
                    return schedule;
                }
            }

            return flight.Schedules.FirstOrDefault();
        }

        private static bool IsScheduleValidOnDate(Schedule schedule, DateOnly date)
        {
            if (date < schedule.ValidFrom || date > schedule.ValidTo)
            {
                return false;
            }

            int dayNumber = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;

            string[] days = schedule.DaysOfWeek.Split(',');

            return days.Contains(dayNumber.ToString());
        }

        private static string? ValidatePassengers(List<PassengerInputDto> passengers)
        {
            int adults = passengers.Count(p => p.Type == PassengerType.Adult);
            int infants = passengers.Count(p => p.Type == PassengerType.Infant);

            if (adults == 0)
            {
                return "At least one adult is required.";
            }

            if (infants > adults)
            {
                return "Each infant needs its own adult.";
            }

            return null;
        }

        private async Task<List<string>> GetTakenSeatsAsync(int flightId, DateOnly date)
        {
            List<string> occupied = await _context.Passengers
                .Where(p => p.Booking.FlightId == flightId
                    && p.Booking.FlightDate == date
                    && p.Booking.Status != BookingStatus.Cancelled
                    && p.SeatNumber != "")
                .Select(p => p.SeatNumber)
                .ToListAsync();

            List<string> blocked = await _context.BlockedSeats
                .Where(b => b.FlightId == flightId)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            occupied.AddRange(blocked);

            return occupied;
        }

        private static string? ValidateSeats(List<PassengerInputDto> passengers, List<string> takenSeats)
        {
            Regex seatPattern = new Regex("^([1-9]|1[0-9]|2[0-8])[A-F]$");

            bool hasYoung = passengers.Any(p => p.Type != PassengerType.Adult);
            List<string> chosen = new List<string>();

            foreach (PassengerInputDto passenger in passengers)
            {
                string seat = passenger.SeatNumber.Trim().ToUpper();

                if (passenger.Type == PassengerType.Infant)
                {
                    if (seat != "")
                    {
                        return "Infants do not get a seat.";
                    }

                    continue;
                }

                if (!seatPattern.IsMatch(seat))
                {
                    return "Seat " + seat + " is not valid.";
                }

                if (takenSeats.Contains(seat) || chosen.Contains(seat))
                {
                    return "Seat " + seat + " is not available.";
                }

                int row = int.Parse(seat.Substring(0, seat.Length - 1));

                if (hasYoung && (row == 12 || row == 13))
                {
                    return "Exit row seats are not allowed when travelling with children or infants.";
                }

                chosen.Add(seat);
            }

            return null;
        }

        private static decimal GetSeatFee(Flight flight, string seatNumber)
        {
            string seat = seatNumber.Trim().ToUpper();

            if (seat == "")
            {
                return 0;
            }

            int row = int.Parse(seat.Substring(0, seat.Length - 1));

            if (row == 12 || row == 13)
            {
                return flight.LegroomSeatFee;
            }

            if (row <= 3)
            {
                return flight.PreferredSeatFee;
            }

            return 0;
        }

        private static decimal GetFare(decimal basePrice, PassengerType type)
        {
            if (type == PassengerType.Child)
            {
                return Math.Round(basePrice * 0.75m);
            }

            if (type == PassengerType.Infant)
            {
                return Math.Round(basePrice * 0.1m);
            }

            return Math.Round(basePrice);
        }

        private async Task<string> GeneratePnrAsync()
        {
            while (true)
            {
                char[] letters = new char[6];

                for (int i = 0; i < letters.Length; i++)
                {
                    letters[i] = PnrChars[Random.Shared.Next(PnrChars.Length)];
                }

                string pnr = new string(letters);

                bool exists = await _context.Bookings.AnyAsync(b => b.Pnr == pnr);

                if (!exists)
                {
                    return pnr;
                }
            }
        }
    }
}
