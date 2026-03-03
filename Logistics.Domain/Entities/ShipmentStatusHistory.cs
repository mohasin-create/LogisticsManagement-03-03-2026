using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.Domain.Entities
{
    public class ShipmentStatusHistory
    {
        [Key]
        public int ShipmentStatusHistoryId { get; set; }
        public int ShipmentId { get; set; }
        public Shipment Shipment { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
    }
    //public class ShipmentStatusHistory
    //{
    //    public int HistoryId { get; set; }
    //    public int ShipmentId { get; set; }
    //    public Shipment Shipment { get; set; } = default!;
    //    public string Status { get; set; } = default!;
    //    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    //    public string? Notes { get; set; }
    //}
}
