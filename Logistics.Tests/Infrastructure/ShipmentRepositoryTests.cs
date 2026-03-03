using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Data;
using Logistics.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;


namespace Logistics.Tests.Infrastructure
{

    public class ShipmentRepositoryTests
    {
        [Fact]
        public async Task GetAllWithJoins_Returns_Client_And_Vehicle()
        {
            var options = new DbContextOptionsBuilder<LogisticsDbContext>()
                .UseInMemoryDatabase("ShipmentRepositoryTests").Options;
            var db = new LogisticsDbContext(options);
            var client = new Client { Name = "C1" };
            var vehicle = new Vehicle { RegistrationNumber = "V1", CapacityKg = 1000 };
            db.Clients.Add(client); db.Vehicles.Add(vehicle);
            db.Shipments.Add(new Shipment { Client = client, Vehicle = vehicle, Origin = "A", Destination = "B", WeightKg = 100 });
            await db.SaveChangesAsync();

            var repo = new ShipmentRepository(db);
            var list = await repo.GetAllWithJoinsAsync();
            Assert.Contains(list, s => s.Client.Name == "C1" && s.Vehicle!.RegistrationNumber == "V1");
        }
    }
}
