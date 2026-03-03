using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Shared.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Logistics.Tests.Middleware
{
   

    public class GlobalExceptionMiddlewareTests
    {
        [Fact]
        public async Task Returns_500_On_Exception()
        {
            var context = new DefaultHttpContext();
            var logger = new Mock<ILogger<GlobalExceptionMiddleware>>();
            var middleware = new GlobalExceptionMiddleware(async _ => throw new Exception("boom"), logger.Object);

            await middleware.Invoke(context);
            Assert.Equal(500, context.Response.StatusCode);
        }
    }
}
