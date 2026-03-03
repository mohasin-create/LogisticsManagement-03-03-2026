using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.DTOs
{
    public class InvoiceDto
    {
        public int ShipmentId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Draft";
    }
}
