using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.Entities
{
    public class Shipment
    {
        public int ShipmentId { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
        public int? VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

        public string Origin { get; set; } = default!;
        public string Destination { get; set; } = default!;
        public int WeightKg { get; set; }
        public string Status { get; set; } = "Planned"; // Planned, InTransit, Delivered, Cancelled
        public DateTime? PickupDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ShipmentStatusHistory> StatusHistory { get; set; } = new List<ShipmentStatusHistory>();
        public Invoice? Invoice { get; set; }
    }
}
