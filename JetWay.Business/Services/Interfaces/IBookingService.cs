using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IBookingService
    {
        Task<(BookingDto? Booking, string? Error)> CreateAsync(CreateBookingDto dto, int? userId);
        Task<BookingDto?> FindAsync(string pnr, string lastName);
        Task<List<BookingDto>> GetAllAsync();
        Task<List<BookingDto>> GetByUserAsync(int userId);
        Task<(BookingDto? Booking, string? Error)> CancelAsync(string pnr, string lastName, int? userId);
    }
}
