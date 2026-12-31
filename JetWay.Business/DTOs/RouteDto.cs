namespace JetWay.Business.DTOs
{
    public class RouteDto
    {
        public int Id { get; set; }
        public int DepartureAirportId { get; set; }
        public string FromCode { get; set; } = string.Empty;
        public string FromCity { get; set; } = string.Empty;
        public int ArrivalAirportId { get; set; }
        public string ToCode { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public int DistanceKm { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsActive { get; set; }
    }
}
