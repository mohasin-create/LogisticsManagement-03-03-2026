using Microsoft.AspNetCore.Mvc;
using Logistics.Domain.DTOs;
using Logistics.Domain.Interfaces;

namespace Logistics.Api.Controllers
{   

    [ApiController]
    [Route("api/[controller]")]
  //  [Microsoft.AspNetCore.Authorization.Authorize(Policy = "AdminOnly")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _service;
        public ClientsController(IClientService service) => _service = service;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
        [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => (await _service.GetAsync(id)) is { } c ? Ok(c) : NotFound();
        [HttpPost] public async Task<IActionResult> Create([FromBody] ClientDto dto) => Created(string.Empty, await _service.CreateAsync(dto));
        [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id, [FromBody] ClientDto dto) { await _service.UpdateAsync(id, dto); return NoContent(); }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return NoContent(); }
    }
}
