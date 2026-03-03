using Microsoft.AspNetCore.Mvc;
using Logistics.Domain.DTOs;
using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Api.Controllers
{    

    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly LogisticsDbContext _db;
        public InvoicesController(LogisticsDbContext db) => _db = db;

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _db.Invoices.Include(i => i.Shipment).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
            => (await _db.Invoices.Include(i => i.Shipment).FirstOrDefaultAsync(i => i.InvoiceId == id)) is { } inv ? Ok(inv) : NotFound();

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoiceDto dto)
        {
            var inv = new Logistics.Domain.Entities.Invoice { ShipmentId = dto.ShipmentId, Amount = dto.Amount, Status = dto.Status };
            _db.Invoices.Add(inv); await _db.SaveChangesAsync(); return Created(string.Empty, inv);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] InvoiceDto dto)
        {
            var inv = await _db.Invoices.FindAsync(id) ?? throw new KeyNotFoundException();
            inv.Amount = dto.Amount; inv.Status = dto.Status;
            if (dto.Status == "Paid") inv.PaidAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(); return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var inv = await _db.Invoices.FindAsync(id) ?? throw new KeyNotFoundException();
            _db.Invoices.Remove(inv); await _db.SaveChangesAsync(); return NoContent();
        }

        [HttpGet("revenue-by-client")]
        public async Task<IActionResult> RevenueByClient()
        {
            var data = await _db.Invoices
                .Where(i => i.Status == "Issued" || i.Status == "Paid")
                .Join(_db.Shipments, i => i.ShipmentId, s => s.ShipmentId, (i, s) => new { i.Amount, s.ClientId })
                .Join(_db.Clients, x => x.ClientId, c => c.ClientId, (x, c) => new { c.Name, x.Amount })
                .GroupBy(x => x.Name)
                .Select(g => new { ClientName = g.Key, TotalRevenue = g.Sum(x => x.Amount) })
                .ToListAsync();
            return Ok(data);
        }
    }
}
