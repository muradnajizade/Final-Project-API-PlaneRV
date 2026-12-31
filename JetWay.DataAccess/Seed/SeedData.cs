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
    }
}
