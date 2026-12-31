using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/schedules")]
    public class AdminSchedulesController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public AdminSchedulesController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ScheduleDto>>> GetAll([FromQuery] int? flightId)
        {
            return Ok(await _scheduleService.GetAllAsync(flightId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ScheduleDto>> GetById(int id)
        {
            ScheduleDto? schedule = await _scheduleService.GetByIdAsync(id);

            if (schedule == null)
            {
                return NotFound();
            }

            return Ok(schedule);
        }

        [HttpPost]
        public async Task<ActionResult<ScheduleDto>> Create(ScheduleInputDto dto)
        {
            (ScheduleDto? schedule, string? error) = await _scheduleService.CreateAsync(dto);

            if (schedule == null)
            {
                return BadRequest(error);
            }

            return Ok(schedule);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ScheduleDto>> Update(int id, ScheduleInputDto dto)
        {
            (ScheduleDto? schedule, string? error) = await _scheduleService.UpdateAsync(id, dto);

            if (schedule == null)
            {
                return BadRequest(error);
            }

            return Ok(schedule);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            string? error = await _scheduleService.DeleteAsync(id);

            if (error != null)
            {
                return BadRequest(error);
            }

            return NoContent();
        }
    }
}
