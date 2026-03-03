using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;


namespace Logistics.Domain.Interfaces
{
   public interface IShipmentService
    {
        Task<Shipment> CreateAsync(ShipmentDto dto);
        Task<Shipment?> GetAsync(int id);
        Task<IEnumerable<Shipment>> GetAllAsync();
        Task UpdateAsync(int id, ShipmentDto dto);
        Task DeleteAsync(int id);
        Task UpdateStatusAsync(int id, string status, string? notes);
        Task<IEnumerable<ShipmentSummaryDto>> MonthlySummaryAsync();

    }
}
