namespace JetWay.Entities
{
    public class Schedule : BaseEntity
    {
        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        public string DaysOfWeek { get; set; } = string.Empty;
        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
