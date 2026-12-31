using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<UserDto?> GetUserAsync(int userId);
    }
}
