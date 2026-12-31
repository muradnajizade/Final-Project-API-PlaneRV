using System.ComponentModel.DataAnnotations;
using JetWay.Entities.Enums;

namespace JetWay.Business.DTOs
{
    public class PassengerInputDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public PassengerType Type { get; set; } = PassengerType.Adult;

        public string SeatNumber { get; set; } = string.Empty;
    }
}
