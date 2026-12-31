namespace JetWay.Business.DTOs
{
    public class RouteInputDto
    {
        public int DepartureAirportId { get; set; }
        public int ArrivalAirportId { get; set; }
        public int DistanceKm { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
