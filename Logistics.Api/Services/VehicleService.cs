using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Data;

namespace Logistics.Api.Services
{

    public class VehicleService : IVehicleService
    {
        private readonly LogisticsDbContext _db;
        public VehicleService(LogisticsDbContext db) => _db = db;

        public async Task<Vehicle> CreateAsync(VehicleDto dto)
        {
            var v = new Vehicle { RegistrationNumber = dto.RegistrationNumber, CapacityKg = dto.CapacityKg, IsActive = dto.IsActive, AssignedDriverId = dto.AssignedDriverId };
            _db.Vehicles.Add(v);
            await _db.SaveChangesAsync();
            return v;
        }

        public Task<Vehicle?> GetAsync(int id) => _db.Vehicles.FindAsync(id).AsTask();
        public Task<IEnumerable<Vehicle>> GetAllAsync() => Task.FromResult<IEnumerable<Vehicle>>(_db.Vehicles);

        public async Task UpdateAsync(int id, VehicleDto dto)
        {
            var v = await _db.Vehicles.FindAsync(id) ?? throw new KeyNotFoundException("Vehicle not found");
            v.RegistrationNumber = dto.RegistrationNumber; v.CapacityKg = dto.CapacityKg; v.IsActive = dto.IsActive; v.AssignedDriverId = dto.AssignedDriverId;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var v = await _db.Vehicles.FindAsync(id) ?? throw new KeyNotFoundException("Vehicle not found");
            _db.Vehicles.Remove(v);
            await _db.SaveChangesAsync();
        }
    }
}
