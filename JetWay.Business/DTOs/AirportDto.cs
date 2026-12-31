namespace JetWay.Business.DTOs
{
    public class AirportDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
