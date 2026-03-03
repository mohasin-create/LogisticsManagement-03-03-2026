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
   

    public class ClientsControllerTests
    {
        [Fact]
        public async Task Create_ReturnsCreated()
        {
            var options = new DbContextOptionsBuilder<LogisticsDbContext>()
                .UseInMemoryDatabase("ClientsControllerTests_Create").Options;
            var db = new LogisticsDbContext(options);
            var service = new ClientService(db);
            var controller = new ClientsController(service);

            var result = await controller.Create(new ClientDto { Name = "Test" }) as CreatedResult;
            Assert.NotNull(result);
        }
    }
}
