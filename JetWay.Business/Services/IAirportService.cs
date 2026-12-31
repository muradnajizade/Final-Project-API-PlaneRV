using JetWay.Business.DTOs;

namespace JetWay.Business.Services
{
    public interface IAirportService
    {
        Task<List<AirportDto>> GetAllAsync();
    }
}
