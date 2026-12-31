using System.ComponentModel.DataAnnotations;

namespace JetWay.Business.DTOs
{
    public class CreateBookingDto
    {
        public int ScheduleId { get; set; }

        public DateOnly FlightDate { get; set; }

        [Required]
        [EmailAddress]
        public string ContactEmail { get; set; } = string.Empty;

        [Required]
        public string ContactPhone { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<PassengerInputDto> Passengers { get; set; } = new List<PassengerInputDto>();

        [Required]
        public PaymentInputDto Payment { get; set; } = new PaymentInputDto();
    }
}
