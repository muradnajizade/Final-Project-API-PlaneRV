using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IFlightService
    {
        Task<List<FlightDto>> SearchAsync(string fromCode, string toCode, DateOnly date);
    }
}
