using JetWay.Business.Services.Interfaces;
using JetWay.Business.DTOs;
using JetWay.DataAccess;
using JetWay.Entities;
using Microsoft.EntityFrameworkCore;

namespace JetWay.Business.Services
{
    public class AirportService : IAirportService
    {
        private readonly AppDbContext _context;

        public AirportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AirportDto>> GetAllAsync()
        {
            List<Airport> airports = await _context.Airports
                .OrderBy(a => a.City)
                .ToListAsync();

            List<AirportDto> result = new List<AirportDto>();

            foreach (Airport airport in airports)
            {
                result.Add(new AirportDto
                {
                    Id = airport.Id,
                    Code = airport.Code,
                    City = airport.City,
                    Country = airport.Country
                });
            }

            return result;
        }
    }
}
