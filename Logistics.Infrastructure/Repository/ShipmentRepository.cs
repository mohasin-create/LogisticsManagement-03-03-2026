using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Infrastructure.Repository;

public class ShipmentRepository
{
    private readonly LogisticsDbContext _db;
    public ShipmentRepository(LogisticsDbContext db) => _db = db;

    public Task<List<Shipment>> GetAllWithJoinsAsync()
        => _db.Shipments.Include(s => s.Client).Include(s => s.Vehicle).ToListAsync();

    public Task<Shipment?> GetByIdAsync(int id)
        => _db.Shipments.Include(s => s.Client).Include(s => s.Vehicle).FirstOrDefaultAsync(s => s.ShipmentId == id);

    public async Task<Shipment> AddAsync(Shipment s)
    {
        await _db.Shipments.AddAsync(s);
        await _db.SaveChangesAsync();
        return s;
    }

    public async Task UpdateAsync(Shipment s)
    {
        _db.Shipments.Update(s);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Shipment s)
    {
        _db.Shipments.Remove(s);
        await _db.SaveChangesAsync();
    }

    //public Task<List<object>> MonthlySummaryAsync()
    //    => _db.Shipments
    //        .GroupBy(s => new { s.Client.Name, Year = s.CreatedAt.Year, Month = s.CreatedAt.Month })
    //        .Select(g => (object)new { ClientName = g.Key.Name, g.Key.Year, g.Key.Month, ShipmentCount = g.Count() })
    //        .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
    //        .ToListAsync();
    public async Task<List<ShipmentSummaryDto>> MonthlySummaryAsync()
    {
        return await _db.Shipments
            .GroupBy(s => new { s.Client.Name, Year = s.CreatedAt.Year, Month = s.CreatedAt.Month })
            .Select(g => new ShipmentSummaryDto
            {
                ClientName = g.Key.Name,
                Year = g.Key.Year,
                Month = g.Key.Month,
                ShipmentCount = g.Count()
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToListAsync();
    }

}