using JetWay.Business.Services.Interfaces;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class RouteService : IRouteService
    {
        private readonly AppDbContext _context;

        public RouteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RouteDto>> GetAllAsync()
        {
            List<Route> routes = await _context.Routes
                .Include(r => r.DepartureAirport)
                .Include(r => r.ArrivalAirport)
                .OrderBy(r => r.Id)
                .ToListAsync();

            return routes.Select(CreateDto).ToList();
        }

        public async Task<RouteDto?> GetByIdAsync(int id)
        {
            Route? route = await FindRouteAsync(id);

            if (route == null)
            {
                return null;
            }

            return CreateDto(route);
        }

        public async Task<(RouteDto? Route, string? Error)> CreateAsync(RouteInputDto dto)
        {
            string? error = await ValidateAsync(dto, 0);

            if (error != null)
            {
                return (null, error);
            }

            Route route = new Route
            {
                DepartureAirportId = dto.DepartureAirportId,
                ArrivalAirportId = dto.ArrivalAirportId,
                DistanceKm = dto.DistanceKm,
                DurationMinutes = dto.DurationMinutes,
                IsActive = dto.IsActive
            };

            _context.Routes.Add(route);
            await _context.SaveChangesAsync();

            return (CreateDto((await FindRouteAsync(route.Id))!), null);
        }

        public async Task<(RouteDto? Route, string? Error)> UpdateAsync(int id, RouteInputDto dto)
        {
            Route? route = await _context.Routes.FindAsync(id);

            if (route == null)
            {
                return (null, "Route was not found.");
            }

            string? error = await ValidateAsync(dto, id);

            if (error != null)
            {
                return (null, error);
            }

            route.DepartureAirportId = dto.DepartureAirportId;
            route.ArrivalAirportId = dto.ArrivalAirportId;
            route.DistanceKm = dto.DistanceKm;
            route.DurationMinutes = dto.DurationMinutes;
            route.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return (CreateDto((await FindRouteAsync(id))!), null);
        }

        public async Task<string?> DeleteAsync(int id)
        {
            Route? route = await _context.Routes.FindAsync(id);

            if (route == null)
            {
                return "Route was not found.";
            }

            bool hasFlights = await _context.Flights.AnyAsync(f => f.RouteId == id);

            if (hasFlights)
            {
                return "This route has flights. Deactivate it instead of deleting.";
            }

            _context.Routes.Remove(route);
            await _context.SaveChangesAsync();

            return null;
        }

        private async Task<string?> ValidateAsync(RouteInputDto dto, int currentId)
        {
            if (dto.DepartureAirportId == dto.ArrivalAirportId)
            {
                return "Departure and arrival airports must be different.";
            }

            int airportCount = await _context.Airports
                .CountAsync(a => a.Id == dto.DepartureAirportId || a.Id == dto.ArrivalAirportId);

            if (airportCount != 2)
            {
                return "Airport was not found.";
            }

            bool exists = await _context.Routes.AnyAsync(r =>
                r.Id != currentId
                && r.DepartureAirportId == dto.DepartureAirportId
                && r.ArrivalAirportId == dto.ArrivalAirportId);

            if (exists)
            {
                return "This route already exists.";
            }

            return null;
        }

        private async Task<Route?> FindRouteAsync(int id)
        {
            return await _context.Routes
                .Include(r => r.DepartureAirport)
                .Include(r => r.ArrivalAirport)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        private static RouteDto CreateDto(Route route)
        {
            return new RouteDto
            {
                Id = route.Id,
                DepartureAirportId = route.DepartureAirportId,
                FromCode = route.DepartureAirport.Code,
                FromCity = route.DepartureAirport.City,
                ArrivalAirportId = route.ArrivalAirportId,
                ToCode = route.ArrivalAirport.Code,
                ToCity = route.ArrivalAirport.City,
                DistanceKm = route.DistanceKm,
                DurationMinutes = route.DurationMinutes,
                IsActive = route.IsActive
            };
        }
    }
}
