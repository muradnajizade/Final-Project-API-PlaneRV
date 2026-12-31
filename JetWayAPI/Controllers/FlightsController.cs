using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<FlightDto>>> Search(string from, string to, DateOnly date)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            {
                return BadRequest("From and to airport codes are required.");
            }

            List<FlightDto> flights = await _flightService.SearchAsync(from, to, date);
            return Ok(flights);
        }
    }
}
