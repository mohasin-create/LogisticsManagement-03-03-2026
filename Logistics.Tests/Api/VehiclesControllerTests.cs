using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Api;
using Logistics.Api.Controllers;
using Logistics.Api.Services;
using Logistics.Domain.DTOs;
using Logistics.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;


namespace Logistics.Tests.Api
{
   
    public class VehiclesControllerTests
    {
        [Fact]
        public async Task Create_ReturnsCreated()
        {
            var options = new DbContextOptionsBuilder<LogisticsDbContext>()
                .UseInMemoryDatabase("VehiclesControllerTests_Create").Options;
            var db = new LogisticsDbContext(options);
            var service = new VehicleService(db);
            var controller = new VehiclesController(service);

            var result = await controller.Create(new VehicleDto { RegistrationNumber = "MH12AB1234", CapacityKg = 1000 }) as CreatedResult;
            Assert.NotNull(result);
        }
    }
}
