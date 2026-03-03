using Logistics.Domain.DTOs;
using Logistics.Infrastructure.Data;
using Logistics.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;
using System.ComponentModel.DataAnnotations;

namespace Logistics.Mvc.ViewModel
{
    public class ShipmentVM : IValidatableObject
    {
        public int ShipmentId { get; set; }
        public int ClientId { get; set; }
        public int? VehicleId { get; set; }
        public string ClientName { get; set; } = "";
        public string VehicleReg { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destination { get; set; } = "";
        public int WeightKg { get; set; }
        public string Status { get; set; } = "Planned";
        // New fields
        public DateTime? PickupDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PickupDate.HasValue && DeliveryDate.HasValue && DeliveryDate.Value < PickupDate.Value)
            {
                yield return new ValidationResult(
                    "Delivery date cannot be earlier than pickup date.",
                    new[] { nameof(DeliveryDate), nameof(PickupDate) });
            }
        }
    }
}
