using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.DTOs
{
    public class VehicleDto
    {
        public int VehicleId { get; set; }              // maps to [VehicleId]
        public required string RegistrationNumber { get; set; }  // maps to [RegistrationNumber]
        public int CapacityKg { get; set; }             // maps to [CapacityKg]
        public bool IsActive { get; set; }              // maps to [IsActive]
        public int? AssignedDriverId { get; set; }      // maps to [AssignedDriverId]

        //public string RegistrationNumber { get; set; } = default!;
        //public int CapacityKg { get; set; }
        //public bool IsActive { get; set; } = true;
        //public int? AssignedDriverId { get; set; }
    }
}
