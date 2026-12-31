using JetWay.Entities;
using JetWay.Entities.Enums;

namespace JetWay.DataAccess.Seed
{
    public static class SeedData
    {
        public static Airport[] GetAirports()
        {
            return new Airport[]
            {
                new Airport { Id = 1, Code = "GYD", City = "Baku", Country = "Azerbaijan" },
                new Airport { Id = 2, Code = "IST", City = "Istanbul", Country = "Türkiye" },
                new Airport { Id = 3, Code = "DXB", City = "Dubai", Country = "UAE" },
                new Airport { Id = 4, Code = "LHR", City = "London", Country = "UK" },
                new Airport { Id = 5, Code = "TBS", City = "Tbilisi", Country = "Georgia" },
                new Airport { Id = 6, Code = "CDG", City = "Paris", Country = "France" },
                new Airport { Id = 7, Code = "FCO", City = "Rome", Country = "Italy" },
                new Airport { Id = 8, Code = "SVO", City = "Moscow", Country = "Russia" },
                new Airport { Id = 9, Code = "JFK", City = "New York", Country = "USA" },
                new Airport { Id = 10, Code = "AYT", City = "Antalya", Country = "Türkiye" },
                new Airport { Id = 11, Code = "BER", City = "Berlin", Country = "Germany" },
                new Airport { Id = 12, Code = "ALA", City = "Almaty", Country = "Kazakhstan" },
                new Airport { Id = 13, Code = "DOH", City = "Doha", Country = "Qatar" }
            };
        }

        public static Route[] GetRoutes()
        {
            return new Route[]
            {
                new Route { Id = 1, DepartureAirportId = 1, ArrivalAirportId = 2, DistanceKm = 1830, DurationMinutes = 185, IsActive = true },
                new Route { Id = 2, DepartureAirportId = 2, ArrivalAirportId = 1, DistanceKm = 1830, DurationMinutes = 190, IsActive = true },
                new Route { Id = 3, DepartureAirportId = 1, ArrivalAirportId = 5, DistanceKm = 480, DurationMinutes = 60, IsActive = true },
                new Route { Id = 4, DepartureAirportId = 1, ArrivalAirportId = 3, DistanceKm = 2350, DurationMinutes = 230, IsActive = true },
                new Route { Id = 5, DepartureAirportId = 1, ArrivalAirportId = 12, DistanceKm = 2960, DurationMinutes = 285, IsActive = false },
                new Route { Id = 6, DepartureAirportId = 1, ArrivalAirportId = 10, DistanceKm = 2120, DurationMinutes = 215, IsActive = true },
                new Route { Id = 7, DepartureAirportId = 1, ArrivalAirportId = 4, DistanceKm = 4120, DurationMinutes = 390, IsActive = true },
                new Route { Id = 8, DepartureAirportId = 1, ArrivalAirportId = 13, DistanceKm = 2260, DurationMinutes = 225, IsActive = true }
            };
        }

        public static Flight[] GetFlights()
        {
            return new Flight[]
            {
                new Flight { Id = 1, Number = "JW 101", Airline = "JetWay Air", Aircraft = "Airbus A320", BasePrice = 150, RouteId = 1, Status = FlightStatus.Active },
                new Flight { Id = 2, Number = "JW 102", Airline = "JetWay Air", Aircraft = "Airbus A320", BasePrice = 150, RouteId = 2, Status = FlightStatus.Active },
                new Flight { Id = 3, Number = "CW 305", Airline = "Caspian Wings", Aircraft = "Embraer E190", BasePrice = 95, RouteId = 3, Status = FlightStatus.Active },
                new Flight { Id = 4, Number = "GS 212", Airline = "Gulf Stream Air", Aircraft = "Boeing 737-800", BasePrice = 330, RouteId = 4, Status = FlightStatus.Active },
                new Flight { Id = 5, Number = "SR 410", Airline = "Silk Road Airways", Aircraft = "Airbus A321", BasePrice = 260, RouteId = 5, Status = FlightStatus.Cancelled },
                new Flight { Id = 6, Number = "AJ 520", Airline = "Anatolia Jet", Aircraft = "Boeing 737-700", BasePrice = 210, RouteId = 6, Status = FlightStatus.Active },
                new Flight { Id = 7, Number = "JW 640", Airline = "JetWay Air", Aircraft = "Boeing 787-8", BasePrice = 520, RouteId = 7, Status = FlightStatus.Active },
                new Flight { Id = 8, Number = "GS 733", Airline = "Gulf Stream Air", Aircraft = "Airbus A330", BasePrice = 380, RouteId = 8, Status = FlightStatus.Active }
            };
        }
    }
}
