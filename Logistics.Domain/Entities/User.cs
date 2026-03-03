using System.ComponentModel.DataAnnotations;

namespace Logistics.Domain.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!; 
        public string Role { get; set; } = "ShipUser"; // Admin or ShipUser
    }
}
