namespace JetWay.Business.DTOs
{
    public class FlightDto
    {
        public int ScheduleId { get; set; }
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Airline { get; set; } = string.Empty;
        public string Aircraft { get; set; } = string.Empty;
        public string FromCode { get; set; } = string.Empty;
        public string FromCity { get; set; } = string.Empty;
        public string ToCode { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
