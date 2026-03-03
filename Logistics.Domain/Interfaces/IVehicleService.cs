using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces
{
    public interface IVehicleService
    {
        Task<Vehicle> CreateAsync(VehicleDto dto);
        Task<Vehicle?> GetAsync(int id);
        Task<IEnumerable<Vehicle>> GetAllAsync();
        Task UpdateAsync(int id, VehicleDto dto);
        Task DeleteAsync(int id);
    }
}
