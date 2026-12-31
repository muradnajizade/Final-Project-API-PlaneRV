namespace JetWay.Business.DTOs
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string DaysOfWeek { get; set; } = string.Empty;
        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTo { get; set; }
        public bool IsActive { get; set; }
    }
}
