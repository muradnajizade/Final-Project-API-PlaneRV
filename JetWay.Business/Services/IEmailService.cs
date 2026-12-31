using JetWay.Business.DTOs;

namespace JetWay.Business.Services
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(BookingDto booking);
    }
}
