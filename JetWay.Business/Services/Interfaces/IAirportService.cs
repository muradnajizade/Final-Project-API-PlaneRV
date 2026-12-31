using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IAirportService
    {
        Task<List<AirportDto>> GetAllAsync();
    }
}
