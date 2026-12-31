using JetWay.Business.DTOs;
using JetWay.Business.Services;
using JetWay.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JetWayAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/admin/routes")]
    public class AdminRoutesController : ControllerBase
    {
        private readonly IRouteService _routeService;

        public AdminRoutesController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RouteDto>>> GetAll()
        {
            return Ok(await _routeService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RouteDto>> GetById(int id)
        {
            RouteDto? route = await _routeService.GetByIdAsync(id);

            if (route == null)
            {
                return NotFound();
            }

            return Ok(route);
        }

        [HttpPost]
        public async Task<ActionResult<RouteDto>> Create(RouteInputDto dto)
        {
            (RouteDto? route, string? error) = await _routeService.CreateAsync(dto);

            if (route == null)
            {
                return BadRequest(error);
            }

            return Ok(route);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RouteDto>> Update(int id, RouteInputDto dto)
        {
            (RouteDto? route, string? error) = await _routeService.UpdateAsync(id, dto);

            if (route == null)
            {
                return BadRequest(error);
            }

            return Ok(route);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            string? error = await _routeService.DeleteAsync(id);

            if (error != null)
            {
                return BadRequest(error);
            }

            return NoContent();
        }
    }
}
