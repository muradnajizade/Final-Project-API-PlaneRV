using System.ComponentModel.DataAnnotations;
using JetWay.Entities.Enums;

namespace JetWay.Business.DTOs
{
    public class FlightInputDto
    {
        [Required]
        public string Number { get; set; } = string.Empty;

        [Required]
        public string Airline { get; set; } = string.Empty;

        [Required]
        public string Aircraft { get; set; } = string.Empty;

        [Range(1, 100000)]
        public decimal BasePrice { get; set; }

        [Range(0, 10000)]
        public decimal PreferredSeatFee { get; set; } = 10;

        [Range(0, 10000)]
        public decimal LegroomSeatFee { get; set; } = 20;

        public FlightStatus Status { get; set; } = FlightStatus.Active;

        public int RouteId { get; set; }
    }
}
