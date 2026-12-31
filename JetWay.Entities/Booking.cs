using JetWay.Entities.Enums;

namespace JetWay.Entities
{
    public class Booking : BaseEntity
    {
        public string Pnr { get; set; } = string.Empty;
        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        public int? UserId { get; set; }
        public User? User { get; set; }
        public DateOnly FlightDate { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
        public Payment? Payment { get; set; }
    }
}
