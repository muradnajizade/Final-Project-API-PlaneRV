using System.Security.Claims;
using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> Create(CreateBookingDto dto)
        {
            (BookingDto? booking, string? error) = await _bookingService.CreateAsync(dto, GetUserId());

            if (booking == null)
            {
                return BadRequest(error);
            }

            return Ok(booking);
        }

        [HttpGet("{pnr}")]
        public async Task<ActionResult<BookingDto>> Find(string pnr, [FromQuery] string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                return BadRequest("Last name is required.");
            }

            BookingDto? booking = await _bookingService.FindAsync(pnr, lastName);

            if (booking == null)
            {
                return NotFound("Booking was not found.");
            }

            return Ok(booking);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<ActionResult<List<BookingDto>>> GetMyBookings()
        {
            int userId = GetUserId()!.Value;

            List<BookingDto> bookings = await _bookingService.GetByUserAsync(userId);

            return Ok(bookings);
        }

        [HttpPost("{pnr}/cancel")]
        public async Task<ActionResult<BookingDto>> Cancel(string pnr, [FromQuery] string lastName = "")
        {
            (BookingDto? booking, string? error) = await _bookingService.CancelAsync(pnr, lastName, GetUserId());

            if (booking == null)
            {
                return BadRequest(error);
            }

            return Ok(booking);
        }

        private int? GetUserId()
        {
            string? value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (value == null)
            {
                return null;
            }

            return int.Parse(value);
        }
    }
}
