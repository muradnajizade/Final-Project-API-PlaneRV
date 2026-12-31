using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/flights")]
    public class AdminFlightsController : ControllerBase
    {
        private readonly IAdminFlightService _flightService;

        public AdminFlightsController(IAdminFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AdminFlightDto>>> GetAll()
        {
            return Ok(await _flightService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AdminFlightDto>> GetById(int id)
        {
            AdminFlightDto? flight = await _flightService.GetByIdAsync(id);

            if (flight == null)
            {
                return NotFound();
            }

            return Ok(flight);
        }

        [HttpPost]
        public async Task<ActionResult<AdminFlightDto>> Create(FlightInputDto dto)
        {
            (AdminFlightDto? flight, string? error) = await _flightService.CreateAsync(dto);

            if (flight == null)
            {
                return BadRequest(error);
            }

            return Ok(flight);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AdminFlightDto>> Update(int id, FlightInputDto dto)
        {
            (AdminFlightDto? flight, string? error) = await _flightService.UpdateAsync(id, dto);

            if (flight == null)
            {
                return BadRequest(error);
            }

            return Ok(flight);
        }

        [HttpPut("{id}/blocked-seats")]
        public async Task<ActionResult<AdminFlightDto>> SetBlockedSeats(int id, BlockedSeatsInputDto dto)
        {
            (AdminFlightDto? flight, string? error) = await _flightService.SetBlockedSeatsAsync(id, dto);

            if (flight == null)
            {
                return BadRequest(error);
            }

            return Ok(flight);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            string? error = await _flightService.DeleteAsync(id);

            if (error != null)
            {
                return BadRequest(error);
            }

            return NoContent();
        }
    }
}
