
using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Api.Services
{

    public class ShipmentService : IShipmentService
    {
        private readonly LogisticsDbContext _db;
        public ShipmentService(LogisticsDbContext db) => _db = db; 

        public async Task<Shipment> CreateAsync(ShipmentDto dto)
        {
            if (dto.VehicleId.HasValue)
            {
                var vehicle = await _db.Vehicles.FindAsync(dto.VehicleId.Value);
                if (vehicle is not null && dto.WeightKg > vehicle.CapacityKg)
                    throw new InvalidOperationException("Weight exceeds vehicle capacity.");
            }

            var entity = new Shipment
            {
                ClientId = dto.ClientId,
                VehicleId = dto.VehicleId,
                Origin = dto.Origin,
                Destination = dto.Destination,
                WeightKg = dto.WeightKg,
                Status = dto.Status,
                PickupDate = dto.PickupDate,
                DeliveryDate = dto.DeliveryDate
            };

            // perform shipment insert and initial history insert in a transaction
            using var tx = await _db.Database.BeginTransactionAsync();  
            try
            {
                _db.Shipments.Add(entity);
                await _db.SaveChangesAsync();

                _db.ShipmentStatusHistories.Add(new ShipmentStatusHistory
                {
                    ShipmentId = entity.ShipmentId,
                    Status = entity.Status,
                    Notes = "Initial status"
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                return entity;
            }
            catch (DbUpdateException ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                throw new InvalidOperationException("An error occurred while saving the entity changes. " + msg, ex);
            }
        }

        public Task<Shipment?> GetAsync(int id)
            => _db.Shipments.Include(s => s.Client).Include(s => s.Vehicle).FirstOrDefaultAsync(s => s.ShipmentId == id);

        public Task<IEnumerable<Shipment>> GetAllAsync()
            => Task.FromResult<IEnumerable<Shipment>>(_db.Shipments.Include(s => s.Client).Include(s => s.Vehicle));

        public async Task UpdateAsync(int id, ShipmentDto dto)
        {
            var s = await _db.Shipments.FindAsync(id) ?? throw new KeyNotFoundException("Shipment not found");
            s.VehicleId = dto.VehicleId;
            s.Origin = dto.Origin;
            s.Destination = dto.Destination;
            s.WeightKg = dto.WeightKg;
            s.Status = dto.Status;
            s.PickupDate = dto.PickupDate;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var s = await _db.Shipments.FindAsync(id) ?? throw new KeyNotFoundException("Shipment not found");
            _db.Shipments.Remove(s);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int id, string status, string? notes)
        {
            var s = await _db.Shipments.FindAsync(id) ?? throw new KeyNotFoundException("Shipment not found");
            s.Status = status;
            if (status == "Delivered") s.DeliveryDate = DateTime.UtcNow;

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                _db.ShipmentStatusHistories.Add(new ShipmentStatusHistory
                {
                    ShipmentId = id,
                    Status = status,
                    Notes = notes
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateException ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                throw new InvalidOperationException("An error occurred while saving the entity changes. " + msg, ex);
            }
        }

        //public async Task<IEnumerable<object>> MonthlySummaryAsync()
        //{
        //    return await _db.Shipments
        //        .GroupBy(s => new { s.Client.Name, Year = s.CreatedAt.Year, Month = s.CreatedAt.Month })
        //        .Select(g => (object)new { ClientName = g.Key.Name, g.Key.Year, g.Key.Month, ShipmentCount = g.Count() })
        //        .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
        //        .ToListAsync();
        //}
      
public async Task<IEnumerable<ShipmentSummaryDto>> MonthlySummaryAsync()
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
}
