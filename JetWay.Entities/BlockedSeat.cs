namespace JetWay.Entities
{
    public class BlockedSeat : BaseEntity
    {
        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        public string SeatNumber { get; set; } = string.Empty;
    }
}
