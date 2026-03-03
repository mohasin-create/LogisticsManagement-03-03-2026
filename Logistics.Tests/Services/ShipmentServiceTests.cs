using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Api;
using Logistics.Api.Services;
using Logistics.Domain.DTOs;
using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;


namespace Logistics.Tests.Services
{
    
    public class ShipmentServiceTests
    {
        [Fact]
        public async Task Rejects_When_Weight_Exceeds_Capacity()
        {
            var options = new DbContextOptionsBuilder<LogisticsDbContext>()
                .UseInMemoryDatabase("ShipmentServiceTests_Capacity").Options;
            var db = new LogisticsDbContext(options);
            db.Vehicles.Add(new Logistics.Domain.Entities.Vehicle { VehicleId = 1, RegistrationNumber = "V1", CapacityKg = 500 });
            await db.SaveChangesAsync();

            var service = new ShipmentService(db);
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateAsync(new ShipmentDto { ClientId = 1, VehicleId = 1, Origin = "A", Destination = "B", WeightKg = 600 }));
        }
    }
}
