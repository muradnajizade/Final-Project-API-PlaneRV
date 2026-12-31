using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/bookings")]
    public class AdminBookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public AdminBookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookingDto>>> GetAll()
        {
            return Ok(await _bookingService.GetAllAsync());
        }
    }
}
