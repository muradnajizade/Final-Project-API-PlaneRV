namespace JetWay.Business.DTOs
{
    public class AdminFlightDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Airline { get; set; } = string.Empty;
        public string Aircraft { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal PreferredSeatFee { get; set; }
        public decimal LegroomSeatFee { get; set; }
        public string Status { get; set; } = string.Empty;
        public int RouteId { get; set; }
        public string FromCode { get; set; } = string.Empty;
        public string ToCode { get; set; } = string.Empty;
        public List<string> BlockedSeats { get; set; } = new List<string>();
    }
}
