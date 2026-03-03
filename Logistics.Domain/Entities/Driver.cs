using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.Entities
{
   
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = default!;
        public string LicenseNumber { get; set; } = default!;
        public string? Phone { get; set; }
        public bool IsAvailable { get; set; } = true;
        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}
