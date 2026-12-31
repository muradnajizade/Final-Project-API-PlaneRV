using JetWay.Business.DTOs;

namespace JetWay.Business.Services
{
    public interface ISeatService
    {
        Task<SeatMapDto?> GetSeatMapAsync(int flightId, DateOnly date);
    }
}
