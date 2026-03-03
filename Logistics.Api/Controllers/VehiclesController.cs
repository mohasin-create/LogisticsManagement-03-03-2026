using Microsoft.AspNetCore.Mvc;
using Logistics.Domain.DTOs;
using Logistics.Domain.Interfaces;


namespace Logistics.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    //[Microsoft.AspNetCore.Authorization.Authorize(Policy = "AdminOnly")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _service;
        public VehiclesController(IVehicleService service) => _service = service;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => (await _service.GetAsync(id)) is { } v ? Ok(v) : NotFound();
        [HttpPost] public async Task<IActionResult> Create([FromBody] VehicleDto dto) => Created(string.Empty, await _service.CreateAsync(dto));
        [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, [FromBody] VehicleDto dto) { await _service.UpdateAsync(id, dto); return NoContent(); }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return NoContent(); }
    }
}
