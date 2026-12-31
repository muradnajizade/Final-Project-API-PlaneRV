using JetWay.Entities.Enums;

namespace JetWay.Entities
{
    public class Flight : BaseEntity
    {
        public string Number { get; set; } = string.Empty;
        public string Airline { get; set; } = string.Empty;
        public string Aircraft { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal PreferredSeatFee { get; set; } = 10;
        public decimal LegroomSeatFee { get; set; } = 20;
        public FlightStatus Status { get; set; } = FlightStatus.Active;
        public int RouteId { get; set; }
        public Route Route { get; set; } = null!;
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<BlockedSeat> BlockedSeats { get; set; } = new List<BlockedSeat>();
    }
}
