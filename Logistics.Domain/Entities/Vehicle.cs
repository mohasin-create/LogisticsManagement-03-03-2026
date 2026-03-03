using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.Entities
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string RegistrationNumber { get; set; } = default!;
        public int CapacityKg { get; set; }
        public bool IsActive { get; set; } = true;
        public int? AssignedDriverId { get; set; }
        public Driver? AssignedDriver { get; set; }
        public ICollection<Shipment>? Shipments { get; set; }
    }

}
