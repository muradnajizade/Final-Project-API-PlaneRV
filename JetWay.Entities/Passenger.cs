using JetWay.Entities.Enums;

namespace JetWay.Entities
{
    public class Passenger : BaseEntity
    {
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public PassengerType Type { get; set; } = PassengerType.Adult;
        public string SeatNumber { get; set; } = string.Empty;
        public decimal SeatFee { get; set; }
    }
}
