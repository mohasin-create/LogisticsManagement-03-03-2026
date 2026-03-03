using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Domain.DTOs
{
   public class ClientDto
    {
        public int ClientId { get; set; }          // maps to [ClientId]
        public string? Name { get; set; }           // maps to [Name]
        public string? ContactEmail { get; set; }  // maps to [ContactEmail]
        public string? ContactPhone { get; set; }  // maps to [ContactPhone]
        public string? Address { get; set; }       // maps to [Address]
        public DateTime CreatedAt { get; set; }    // maps to [CreatedAt]
        //public string Name { get; set; } = default!;
        //public string? ContactEmail { get; set; }
        //public string? ContactPhone { get; set; }
        //public string? Address { get; set; }
    }
}
