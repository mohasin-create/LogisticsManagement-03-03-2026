using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.Entities
{   
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int ShipmentId { get; set; }
        public Shipment Shipment { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Draft"; // Draft, Issued, Paid, Cancelled
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
    }
}
