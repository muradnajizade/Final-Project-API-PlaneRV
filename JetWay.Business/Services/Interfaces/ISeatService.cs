using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface ISeatService
    {
        Task<SeatMapDto?> GetSeatMapAsync(int flightId, DateOnly date);
    }
}
