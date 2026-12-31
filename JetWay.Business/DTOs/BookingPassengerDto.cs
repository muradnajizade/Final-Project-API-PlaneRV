namespace JetWay.Business.DTOs
{
    public class BookingPassengerDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Type { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public decimal SeatFee { get; set; }
    }
}
