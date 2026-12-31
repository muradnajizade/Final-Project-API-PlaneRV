namespace JetWay.Business.DTOs
{
    public class SeatMapDto
    {
        public int FlightId { get; set; }
        public DateOnly Date { get; set; }
        public decimal PreferredSeatFee { get; set; }
        public decimal LegroomSeatFee { get; set; }
        public List<string> BlockedSeats { get; set; } = new List<string>();
        public List<string> OccupiedSeats { get; set; } = new List<string>();
    }
}
