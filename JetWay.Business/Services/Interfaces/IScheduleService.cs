using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<List<ScheduleDto>> GetAllAsync(int? flightId);
        Task<ScheduleDto?> GetByIdAsync(int id);
        Task<(ScheduleDto? Schedule, string? Error)> CreateAsync(ScheduleInputDto dto);
        Task<(ScheduleDto? Schedule, string? Error)> UpdateAsync(int id, ScheduleInputDto dto);
        Task<string?> DeleteAsync(int id);
    }
}
