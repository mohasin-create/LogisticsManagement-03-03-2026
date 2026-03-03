using Microsoft.AspNetCore.Mvc;
using global::Logistics.Domain.DTOs;
using global::Logistics.Domain.Interfaces;

namespace Logistics.Api.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    //[Microsoft.AspNetCore.Authorization.Authorize(Policy = "ShipOnly")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _service;
        public ShipmentsController(IShipmentService service) => _service = service;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => (await _service.GetAsync(id)) is { } s ? Ok(s) : NotFound();
        [HttpPost] public async Task<IActionResult> Create([FromBody] ShipmentDto dto) => Created(string.Empty, await _service.CreateAsync(dto));
        [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, [FromBody] ShipmentDto dto) { await _service.UpdateAsync(id, dto); return NoContent(); }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return NoContent(); }
        [HttpPost("{id:int}/status")] public async Task<IActionResult> UpdateStatus(int id, [FromBody] dynamic payload) { await _service.UpdateStatusAsync(id, (string)payload.status, (string?)payload.notes); return NoContent(); }
        [HttpGet("summary/monthly")] public async Task<IActionResult> MonthlySummary() => Ok(await _service.MonthlySummaryAsync());
    }
}
