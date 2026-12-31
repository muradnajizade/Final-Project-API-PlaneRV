using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IRouteService
    {
        Task<List<RouteDto>> GetAllAsync();
        Task<RouteDto?> GetByIdAsync(int id);
        Task<(RouteDto? Route, string? Error)> CreateAsync(RouteInputDto dto);
        Task<(RouteDto? Route, string? Error)> UpdateAsync(int id, RouteInputDto dto);
        Task<string?> DeleteAsync(int id);
    }
}
