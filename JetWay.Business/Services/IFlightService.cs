using JetWay.Business.DTOs;

namespace JetWay.Business.Services
{
    public interface IFlightService
    {
        Task<List<FlightDto>> SearchAsync(string fromCode, string toCode, DateOnly date);
    }
}
