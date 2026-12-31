using System.ComponentModel.DataAnnotations;

namespace JetWay.Business.DTOs
{
    public class ScheduleInputDto
    {
        public int FlightId { get; set; }

        [Required]
        public string DaysOfWeek { get; set; } = "1,2,3,4,5,6,7";

        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
