using JetWay.Business.DTOs;

namespace JetWay.Business.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(BookingDto booking);
    }
}
