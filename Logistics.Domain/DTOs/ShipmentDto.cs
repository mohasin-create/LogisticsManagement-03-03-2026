using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.DTOs
{
    public class ShipmentDto : IValidatableObject
    {
        public int ClientId { get; set; }
        public int? VehicleId { get; set; }
        public string Origin { get; set; } = default!;
        public string Destination { get; set; } = default!;
        public int WeightKg { get; set; }
        public string Status { get; set; } = "Planned";
        public DateTime? PickupDate { get; set; }
        public DateTime? DeliveryDate { get; set; } // Added: Delivery date (nullable)

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PickupDate.HasValue && DeliveryDate.HasValue && DeliveryDate.Value < PickupDate.Value)
            {
                yield return new ValidationResult(
                    "DeliveryDate cannot be earlier than PickupDate.",
                    new[] { nameof(DeliveryDate), nameof(PickupDate) });
            }
        }
    }
}
