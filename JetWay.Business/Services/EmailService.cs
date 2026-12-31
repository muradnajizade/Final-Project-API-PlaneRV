using JetWay.Business.Services.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Text;
using JetWay.Business.DTOs;
using JetWay.Business.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JetWay.Business.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task SendBookingConfirmationAsync(BookingDto booking)
        {
            if (!_settings.Enabled || string.IsNullOrEmpty(_settings.SenderEmail) || string.IsNullOrEmpty(_settings.Password))
            {
                return;
            }

            try
            {
                using MailMessage message = new MailMessage();
                message.From = new MailAddress(_settings.SenderEmail, _settings.SenderName);
                message.To.Add(booking.ContactEmail);
                message.Subject = "JetWay booking confirmation - " + booking.Pnr;
                message.Body = CreateBody(booking);
                message.IsBodyHtml = true;

                using SmtpClient client = new SmtpClient(_settings.Host, _settings.Port);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_settings.SenderEmail, _settings.Password);

                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send confirmation email for booking {Pnr}", booking.Pnr);
            }
        }

        private static string CreateBody(BookingDto booking)
        {
            StringBuilder builder = new StringBuilder();

            builder.Append("<h2>Your booking is confirmed</h2>");
            builder.Append("<p>Booking reference (PNR): <strong>" + booking.Pnr + "</strong></p>");
            builder.Append("<p>Flight " + booking.FlightNumber + " (" + booking.Airline + ")</p>");
            builder.Append("<p>" + booking.FromCity + " (" + booking.FromCode + ") to " + booking.ToCity + " (" + booking.ToCode + ")</p>");
            builder.Append("<p>Date: " + booking.FlightDate.ToString("yyyy-MM-dd") + ", departure " + booking.DepartureTime.ToString("HH:mm") + ", arrival " + booking.ArrivalTime.ToString("HH:mm") + "</p>");
            builder.Append("<h3>Passengers</h3><ul>");

            foreach (BookingPassengerDto passenger in booking.Passengers)
            {
                string seat = passenger.SeatNumber == "" ? "no seat" : "seat " + passenger.SeatNumber;
                builder.Append("<li>" + passenger.FirstName + " " + passenger.LastName + " - " + seat + "</li>");
            }

            builder.Append("</ul>");
            builder.Append("<p>Total paid: <strong>" + booking.TotalAmount.ToString("0.00") + "</strong> (card ending " + booking.CardLast4 + ")</p>");
            builder.Append("<p>Thank you for flying with JetWay.</p>");

            return builder.ToString();
        }
    }
}
