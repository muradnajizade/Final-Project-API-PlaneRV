using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Route("api/flights/{flightId}/seats")]
    public class SeatsController : ControllerBase
    {
        private readonly ISeatService _seatService;

        public SeatsController(ISeatService seatService)
        {
            _seatService = seatService;
        }

        [HttpGet]
        public async Task<ActionResult<SeatMapDto>> GetSeatMap(int flightId, [FromQuery] DateOnly date)
        {
            SeatMapDto? seatMap = await _seatService.GetSeatMapAsync(flightId, date);

            if (seatMap == null)
            {
                return NotFound("Flight not found.");
            }

            return Ok(seatMap);
        }
    }
}
