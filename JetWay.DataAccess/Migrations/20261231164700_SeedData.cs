using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JetWay.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Airports",
                columns: new[] { "Id", "City", "Code", "Country" },
                values: new object[,]
                {
                    { 1, "Baku", "GYD", "Azerbaijan" },
                    { 2, "Istanbul", "IST", "Türkiye" },
                    { 3, "Dubai", "DXB", "UAE" },
                    { 4, "London", "LHR", "UK" },
                    { 5, "Tbilisi", "TBS", "Georgia" },
                    { 6, "Paris", "CDG", "France" },
                    { 7, "Rome", "FCO", "Italy" },
                    { 8, "Moscow", "SVO", "Russia" },
                    { 9, "New York", "JFK", "USA" },
                    { 10, "Antalya", "AYT", "Türkiye" },
                    { 11, "Berlin", "BER", "Germany" },
                    { 12, "Almaty", "ALA", "Kazakhstan" },
                    { 13, "Doha", "DOH", "Qatar" }
                });

            migrationBuilder.InsertData(
                table: "Routes",
                columns: new[] { "Id", "ArrivalAirportId", "DepartureAirportId", "DistanceKm", "DurationMinutes", "IsActive" },
                values: new object[,]
                {
                    { 1, 2, 1, 1830, 185, true },
                    { 2, 1, 2, 1830, 190, true },
                    { 3, 5, 1, 480, 60, true },
                    { 4, 3, 1, 2350, 230, true },
                    { 5, 12, 1, 2960, 285, false },
                    { 6, 10, 1, 2120, 215, true },
                    { 7, 4, 1, 4120, 390, true },
                    { 8, 13, 1, 2260, 225, true }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "Aircraft", "Airline", "BasePrice", "LegroomSeatFee", "Number", "PreferredSeatFee", "RouteId", "Status" },
                values: new object[,]
                {
                    { 1, "Airbus A320", "JetWay Air", 150m, 20m, "JW 101", 10m, 1, 1 },
                    { 2, "Airbus A320", "JetWay Air", 150m, 20m, "JW 102", 10m, 2, 1 },
                    { 3, "Embraer E190", "Caspian Wings", 95m, 20m, "CW 305", 10m, 3, 1 },
                    { 4, "Boeing 737-800", "Gulf Stream Air", 330m, 20m, "GS 212", 10m, 4, 1 },
                    { 5, "Airbus A321", "Silk Road Airways", 260m, 20m, "SR 410", 10m, 5, 2 },
                    { 6, "Boeing 737-700", "Anatolia Jet", 210m, 20m, "AJ 520", 10m, 6, 1 },
                    { 7, "Boeing 787-8", "JetWay Air", 520m, 20m, "JW 640", 10m, 7, 1 },
                    { 8, "Airbus A330", "Gulf Stream Air", 380m, 20m, "GS 733", 10m, 8, 1 }
                });

            migrationBuilder.InsertData(
                table: "Schedules",
                columns: new[] { "Id", "ArrivalTime", "DaysOfWeek", "DepartureTime", "FlightId", "IsActive", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, new TimeOnly(11, 40, 0), "1,2,3,4,5,6,7", new TimeOnly(9, 15, 0), 1, true, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31) },
                    { 2, new TimeOnly(15, 30, 0), "1,2,3,4,5,6,7", new TimeOnly(13, 0, 0), 2, true, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31) },
                    { 3, new TimeOnly(9, 5, 0), "1,3,5,7", new TimeOnly(8, 0, 0), 3, true, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31) },
                    { 4, new TimeOnly(6, 55, 0), "2,4,6", new TimeOnly(3, 10, 0), 4, true, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31) },
                    { 5, new TimeOnly(2, 30, 0), "5", new TimeOnly(21, 45, 0), 5, false, new DateOnly(2027, 3, 1), new DateOnly(2027, 10, 31) },
                    { 6, new TimeOnly(10, 55, 0), "1,4,6,7", new TimeOnly(7, 20, 0), 6, true, new DateOnly(2027, 5, 1), new DateOnly(2027, 10, 15) },
                    { 7, new TimeOnly(6, 45, 0), "3,6", new TimeOnly(2, 15, 0), 7, true, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Schedules",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Airports",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
