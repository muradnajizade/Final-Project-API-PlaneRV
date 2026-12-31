namespace JetWay.Business.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string Pnr { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string FlightNumber { get; set; } = string.Empty;
        public string Airline { get; set; } = string.Empty;
        public string FromCode { get; set; } = string.Empty;
        public string FromCity { get; set; } = string.Empty;
        public string ToCode { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public DateOnly FlightDate { get; set; }
        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string CardBrand { get; set; } = string.Empty;
        public string CardLast4 { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<BookingPassengerDto> Passengers { get; set; } = new List<BookingPassengerDto>();
    }
}
