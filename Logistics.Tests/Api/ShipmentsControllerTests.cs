using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Api;
using Logistics.Api.Controllers;
using Logistics.Api.Services;
using Logistics.Domain.DTOs;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Data;
using Logistics.Mvc.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;


namespace Logistics.Tests.Api
{

    public class ShipmentsControllerTests
    {
        // Simple delegating handler that uses a responder func to produce responses
        private class TestHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

            public TestHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            {
                _responder = responder ?? throw new ArgumentNullException(nameof(responder));
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(_responder(request));
            }
        }

        //private static HttpClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> responder)
        //{
        //    var handler = new TestHttpMessageHandler(responder);
        //    var client = new HttpClient(handler)
        //    {
        //        BaseAddress = new Uri("http://localhost/")
        //    };
        //    return client;
        //}

        //private static Mock<IHttpClientFactory> CreateFactoryReturning(HttpClient client)
        //{
        //    var factoryMock = new Mock<IHttpClientFactory>();
        //    factoryMock.Setup(f => f.CreateClient("LogisticsApi")).Returns(client);
        //    return factoryMock;
        //}

        //[Fact]
        //public async Task Index_ReturnsView_WithShipments()
        //{
        //    var shipments = new List<ShipmentVM>
        //    {
        //        new ShipmentVM { ShipmentId = 1, Origin = "A", Destination = "B" }
        //    };
        //    var json = JsonSerializer.Serialize(shipments);

        //    var client = CreateClient(req =>
        //        new HttpResponseMessage(HttpStatusCode.OK)
        //        {
        //            Content = new StringContent(json, Encoding.UTF8, "application/json")
        //        });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var result = await ctrl.Index();

        //    var view = Assert.IsType<ViewResult>(result);
        //    var model = Assert.IsAssignableFrom<List<ShipmentVM>>(view.Model);
        //    Assert.Single(model);
        //    Assert.Equal(1, model[0].ShipmentId);
        //}

        //[Fact]
        //public void CreateGet_ReturnsView_WithEmptyModel()
        //{
        //    var factory = CreateFactoryReturning(CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)));
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var result = ctrl.Create();

        //    var view = Assert.IsType<ViewResult>(result);
        //    var model = Assert.IsType<ShipmentVM>(view.Model);
        //    Assert.Equal(0, model.ShipmentId);
        //}

        //[Fact]
        //public async Task CreatePost_InvalidModelState_ReturnsViewWithSameModel()
        //{
        //    var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    // make model state invalid
        //    ctrl.ModelState.AddModelError("ClientId", "Required");

        //    var vm = new ShipmentVM { ClientId = 0 };

        //    var result = await ctrl.Create(vm);

        //    var view = Assert.IsType<ViewResult>(result);
        //    Assert.Same(vm, view.Model);
        //}

        //[Fact]
        //public async Task CreatePost_ApiSuccess_RedirectsToIndex()
        //{
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Post && req.RequestUri?.AbsolutePath.EndsWith("/api/Shipments") == true)
        //            return new HttpResponseMessage(HttpStatusCode.Created);
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var vm = new ShipmentVM { ClientId = 1, Origin = "A", Destination = "B" };

        //    var result = await ctrl.Create(vm);

        //    var redirect = Assert.IsType<RedirectToActionResult>(result);
        //    Assert.Equal(nameof(ShipmentsController.Index), redirect.ActionName);
        //}

        //[Fact]
        //public async Task CreatePost_ApiFailure_ReturnsViewAndAddsModelError()
        //{
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Post) return new HttpResponseMessage(HttpStatusCode.InternalServerError);
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var vm = new ShipmentVM { ClientId = 1 };

        //    var result = await ctrl.Create(vm);

        //    var view = Assert.IsType<ViewResult>(result);
        //    Assert.Same(vm, view.Model);
        //    Assert.False(ctrl.ModelState.IsValid);
        //    Assert.True(ctrl.ModelState.ErrorCount > 0);
        //}

        //[Fact]
        //public async Task EditGet_Found_ReturnsViewWithShipment()
        //{
        //    var shipment = new ShipmentVM { ShipmentId = 5, Origin = "X", Destination = "Y" };
        //    var json = JsonSerializer.Serialize(shipment);

        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Get && req.RequestUri?.AbsolutePath.EndsWith("/api/Shipments/5") == true)
        //            return new HttpResponseMessage(HttpStatusCode.OK)
        //            {
        //                Content = new StringContent(json, Encoding.UTF8, "application/json")
        //            };
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var result = await ctrl.Edit(5);

        //    var view = Assert.IsType<ViewResult>(result);
        //    var model = Assert.IsType<ShipmentVM>(view.Model);
        //    Assert.Equal(5, model.ShipmentId);
        //    Assert.Equal("X", model.Origin);
        //}

        //[Fact]
        //public async Task EditGet_NotFound_ReturnsNotFound()
        //{
        //    // Return JSON "null" so GetFromJsonAsync returns null
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Get) return new HttpResponseMessage(HttpStatusCode.OK)
        //        {
        //            Content = new StringContent("null", Encoding.UTF8, "application/json")
        //        };
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var result = await ctrl.Edit(99);

        //    Assert.IsType<NotFoundResult>(result);
        //}

        //[Fact]
        //public async Task EditPost_InvalidModelState_ReturnsViewWithModel()
        //{
        //    var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK));
        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    ctrl.ModelState.AddModelError("Origin", "Required");

        //    var vm = new ShipmentVM { ShipmentId = 2 };

        //    var result = await ctrl.Edit(2, vm);

        //    var view = Assert.IsType<ViewResult>(result);
        //    Assert.Same(vm, view.Model);
        //}

        //[Fact]
        //public async Task EditPost_ApiSuccess_RedirectsToIndex()
        //{
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Put && req.RequestUri?.AbsolutePath.EndsWith("/api/Shipments/2") == true)
        //            return new HttpResponseMessage(HttpStatusCode.NoContent);
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var vm = new ShipmentVM { ShipmentId = 2 };

        //    var result = await ctrl.Edit(2, vm);

        //    var redirect = Assert.IsType<RedirectToActionResult>(result);
        //    Assert.Equal(nameof(ShipmentsController.Index), redirect.ActionName);
        //}

        //[Fact]
        //public async Task EditPost_ApiFailure_ReturnsViewAndAddsModelError()
        //{
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Put) return new HttpResponseMessage(HttpStatusCode.InternalServerError);
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var vm = new ShipmentVM { ShipmentId = 3 };

        //    var result = await ctrl.Edit(3, vm);

        //    var view = Assert.IsType<ViewResult>(result);
        //    Assert.Same(vm, view.Model);
        //    Assert.False(ctrl.ModelState.IsValid);
        //    Assert.True(ctrl.ModelState.ErrorCount > 0);
        //}

        //[Fact]
        //public async Task Delete_Post_RedirectsToIndex()
        //{
        //    var client = CreateClient(req =>
        //    {
        //        if (req.Method == HttpMethod.Delete && req.RequestUri?.AbsolutePath.EndsWith("/api/Shipments/7") == true)
        //            return new HttpResponseMessage(HttpStatusCode.NoContent);
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    });

        //    var factory = CreateFactoryReturning(client);
        //    var ctrl = new ShipmentsController(factory.Object);

        //    var result = await ctrl.Delete(7);

        //    var redirect = Assert.IsType<RedirectToActionResult>(result);
        //    Assert.Equal(nameof(ShipmentsController.Index), redirect.ActionName);
        // }
    }
}
