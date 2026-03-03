
using Logistics.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Logistics.Domain.DTOs; // or your DTO namespace
using System.Net.Http;
using System.Net.Http.Json;
using System.Linq;

namespace Logistics.Mvc.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly HttpClient _httpClient;

        public VehiclesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LogisticsApiWithAuth");
        }

        // GET: /Vehicles
        public async Task<IActionResult> Index()
        {
            var vehicles = await _httpClient.GetFromJsonAsync<List<VehicleDto>>("api/Vehicles");
            return View(vehicles);
        }

        // GET: /Vehicles/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var vehicle = await _httpClient.GetFromJsonAsync<VehicleDto>($"api/Vehicles/{id}");
            if (vehicle == null)
                return NotFound();

            return View(vehicle);
        }

        // GET: /Vehicles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Vehicles/Create
        [HttpPost]
        public async Task<IActionResult> Create(VehicleDto vehicle)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Vehicles", vehicle);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(vehicle);
        }

        // GET: /Vehicles/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var vehicle = await _httpClient.GetFromJsonAsync<VehicleDto>($"api/Vehicles/{id}");
            if (vehicle == null)
                return NotFound();

            return View(vehicle);
        }

        // POST: /Vehicles/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, VehicleDto vehicle)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Vehicles/{id}", vehicle);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(vehicle);
        }

        // GET: /Vehicles/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var vehicle = await _httpClient.GetFromJsonAsync<VehicleDto>($"api/Vehicles/{id}");
            if (vehicle == null)
                return NotFound();

            return View(vehicle);
        }

        // POST: /Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Vehicles/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return Problem("Unable to delete vehicle");
        }
    }
}
//namespace Logistics.Mvc.Controllers
//{
//    public class VehiclesController : Controller
//    {
//        private readonly HttpClient _httpClient;

//        public VehiclesController(IHttpClientFactory httpClientFactory)
//        {
//            _httpClient = httpClientFactory.CreateClient("LogisticsApi");
//        }

//        // GET: /Vehicles
//        public async Task<IActionResult> Index()
//        {
//            var vehicles = await _httpClient.GetFromJsonAsync<List<VehicleDto>>("api/Vehicles");
//            return View(vehicles);
//        }

//        // GET: /Vehicles/Details/5
//        public async Task<IActionResult> Details(int id)
//        {
//            var vehicle = await _httpClient.GetFromJsonAsync<VehicleDto>($"api/Vehicles/{id}");
//            if (vehicle == null)
//                return NotFound();

//            return View(vehicle);
//        }

//        // POST: /Vehicles/Create
//        [HttpPost]
//        public async Task<IActionResult> Create(VehicleDto vehicle)
//        {
//            var response = await _httpClient.PostAsJsonAsync("api/Vehicles", vehicle);
//            if (response.IsSuccessStatusCode)
//                return RedirectToAction(nameof(Index));

//            return View(vehicle);
//        }

//        // PUT: /Vehicles/Edit/5
//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, VehicleDto vehicle)
//        {
//            var response = await _httpClient.PutAsJsonAsync($"api/Vehicles/{id}", vehicle);
//            if (response.IsSuccessStatusCode)
//                return RedirectToAction(nameof(Index));

//            return View(vehicle);
//        }

//        // DELETE: /Vehicles/Delete/5
//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var response = await _httpClient.DeleteAsync($"api/Vehicles/{id}");
//            if (response.IsSuccessStatusCode)
//                return RedirectToAction(nameof(Index));

//            return Problem("Unable to delete vehicle");
//        }
//    }
//}