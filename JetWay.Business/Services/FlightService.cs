using JetWay.Business.Services.Interfaces;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using JetWay.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class FlightService : IFlightService
    {
        private readonly AppDbContext _context;

        public FlightService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FlightDto>> SearchAsync(string fromCode, string toCode, DateOnly date)
        {
            fromCode = fromCode.Trim().ToUpper();
            toCode = toCode.Trim().ToUpper();

            int dayNumber = GetDayNumber(date);

            List<Schedule> schedules = await _context.Schedules
                .Include(s => s.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.DepartureAirport)
                .Include(s => s.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.ArrivalAirport)
                .Where(s => s.IsActive
                    && s.Flight.Status == FlightStatus.Active
                    && s.Flight.Route.IsActive
                    && s.Flight.Route.DepartureAirport.Code == fromCode
                    && s.Flight.Route.ArrivalAirport.Code == toCode
                    && s.ValidFrom <= date
                    && s.ValidTo >= date)
                .ToListAsync();

            List<FlightDto> result = new List<FlightDto>();

            foreach (Schedule schedule in schedules)
            {
                string[] days = schedule.DaysOfWeek.Split(',');

                if (days.Contains(dayNumber.ToString()))
                {
                    result.Add(CreateDto(schedule, date));
                }
            }

            return result.OrderBy(f => f.DepartureTime).ToList();
        }

        private static int GetDayNumber(DateOnly date)
        {
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                return 7;
            }

            return (int)date.DayOfWeek;
        }

        private static FlightDto CreateDto(Schedule schedule, DateOnly date)
        {
            Flight flight = schedule.Flight;
            Route route = flight.Route;

            return new FlightDto
            {
                ScheduleId = schedule.Id,
                FlightId = flight.Id,
                FlightNumber = flight.Number,
                Airline = flight.Airline,
                Aircraft = flight.Aircraft,
                FromCode = route.DepartureAirport.Code,
                FromCity = route.DepartureAirport.City,
                ToCode = route.ArrivalAirport.Code,
                ToCity = route.ArrivalAirport.City,
                Date = date,
                DepartureTime = schedule.DepartureTime,
                ArrivalTime = schedule.ArrivalTime,
                DurationMinutes = route.DurationMinutes,
                Price = flight.BasePrice
            };
        }
    }
}
