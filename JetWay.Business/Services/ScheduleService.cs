using JetWay.Business.Services.Interfaces;
using System.Text.RegularExpressions;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly AppDbContext _context;

        public ScheduleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ScheduleDto>> GetAllAsync(int? flightId)
        {
            IQueryable<Schedule> query = _context.Schedules.Include(s => s.Flight);

            if (flightId != null)
            {
                query = query.Where(s => s.FlightId == flightId);
            }

            List<Schedule> schedules = await query.OrderBy(s => s.FlightId).ThenBy(s => s.DepartureTime).ToListAsync();

            return schedules.Select(CreateDto).ToList();
        }

        public async Task<ScheduleDto?> GetByIdAsync(int id)
        {
            Schedule? schedule = await _context.Schedules
                .Include(s => s.Flight)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                return null;
            }

            return CreateDto(schedule);
        }

        public async Task<(ScheduleDto? Schedule, string? Error)> CreateAsync(ScheduleInputDto dto)
        {
            string? error = await ValidateAsync(dto);

            if (error != null)
            {
                return (null, error);
            }

            Schedule schedule = new Schedule();
            FillSchedule(schedule, dto);

            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(schedule.Id), null);
        }

        public async Task<(ScheduleDto? Schedule, string? Error)> UpdateAsync(int id, ScheduleInputDto dto)
        {
            Schedule? schedule = await _context.Schedules.FindAsync(id);

            if (schedule == null)
            {
                return (null, "Schedule was not found.");
            }

            string? error = await ValidateAsync(dto);

            if (error != null)
            {
                return (null, error);
            }

            FillSchedule(schedule, dto);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(id), null);
        }

        public async Task<string?> DeleteAsync(int id)
        {
            Schedule? schedule = await _context.Schedules.FindAsync(id);

            if (schedule == null)
            {
                return "Schedule was not found.";
            }

            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();

            return null;
        }

        private async Task<string?> ValidateAsync(ScheduleInputDto dto)
        {
            bool flightExists = await _context.Flights.AnyAsync(f => f.Id == dto.FlightId);

            if (!flightExists)
            {
                return "Flight was not found.";
            }

            if (!Regex.IsMatch(dto.DaysOfWeek, "^[1-7](,[1-7])*$"))
            {
                return "Days of week must look like 1,3,5 (1 = Monday, 7 = Sunday).";
            }

            if (dto.ValidTo < dto.ValidFrom)
            {
                return "Valid to date cannot be before valid from date.";
            }

            return null;
        }

        private static void FillSchedule(Schedule schedule, ScheduleInputDto dto)
        {
            schedule.FlightId = dto.FlightId;
            schedule.DaysOfWeek = dto.DaysOfWeek;
            schedule.DepartureTime = dto.DepartureTime;
            schedule.ArrivalTime = dto.ArrivalTime;
            schedule.ValidFrom = dto.ValidFrom;
            schedule.ValidTo = dto.ValidTo;
            schedule.IsActive = dto.IsActive;
        }

        private static ScheduleDto CreateDto(Schedule schedule)
        {
            return new ScheduleDto
            {
                Id = schedule.Id,
                FlightId = schedule.FlightId,
                FlightNumber = schedule.Flight.Number,
                DaysOfWeek = schedule.DaysOfWeek,
                DepartureTime = schedule.DepartureTime,
                ArrivalTime = schedule.ArrivalTime,
                ValidFrom = schedule.ValidFrom,
                ValidTo = schedule.ValidTo,
                IsActive = schedule.IsActive
            };
        }
    }
}
