using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IAdminFlightService
    {
        Task<List<AdminFlightDto>> GetAllAsync();
        Task<AdminFlightDto?> GetByIdAsync(int id);
        Task<(AdminFlightDto? Flight, string? Error)> CreateAsync(FlightInputDto dto);
        Task<(AdminFlightDto? Flight, string? Error)> UpdateAsync(int id, FlightInputDto dto);
        Task<string?> DeleteAsync(int id);
        Task<(AdminFlightDto? Flight, string? Error)> SetBlockedSeatsAsync(int id, BlockedSeatsInputDto dto);
    }
}
