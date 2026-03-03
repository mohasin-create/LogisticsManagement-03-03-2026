using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Logistics.Mvc.ViewModel;
using Logistics.Domain.DTOs;
using System.Text.Json;
using System.Linq;

namespace Logistics.Mvc.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly HttpClient _http;

        public ShipmentsController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
            _http.BaseAddress = new Uri("https://localhost:7037/");
             
            // _http = httpClientFactory.CreateClient("LogisticsApiWithAuth");
        }

        // helper to load select lists
        private async Task LoadClientsAndVehiclesAsync()
        {
            var clients = await _http.GetFromJsonAsync<List<ClientDto>>("api/Clients");
            ViewBag.Clients = clients ?? new List<ClientDto>();

            var vehicles = await _http.GetFromJsonAsync<List<VehicleDto>>("api/Vehicles");
            ViewBag.Vehicles = vehicles ?? new List<VehicleDto>();
        }

        // GET: /Shipments
        public async Task<IActionResult> Index()
        {
            var shipments = await _http.GetFromJsonAsync<List<ShipmentVM>>("api/Shipments");
            return View(shipments);
        }

        // GET: /Shipments/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadClientsAndVehiclesAsync();
            return View(new ShipmentVM());
        }   

        // POST: /Shipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShipmentVM vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsAndVehiclesAsync();
                return View(vm);
            }

            var dto = new ShipmentDto
            {
                ClientId = vm.ClientId,
                VehicleId = vm.VehicleId,
                Origin = vm.Origin,
                Destination = vm.Destination,
                WeightKg = vm.WeightKg,
                Status = vm.Status,
                PickupDate = vm.PickupDate,
                DeliveryDate = vm.DeliveryDate
            };

            HttpResponseMessage response;
            try
            {
                response = await _http.PostAsJsonAsync("api/Shipments", dto);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", "Unable to reach API: " + ex.Message);
                await LoadClientsAndVehiclesAsync();
                return View(vm);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Shipment created successfully.";
                // PRG - redirect to Index so TempData is shown
                return RedirectToAction(nameof(Index));
            }

            // parse error response (ProblemDetails or plain text)
            var content = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("errors", out var errorsElem))
                {
                    foreach (var prop in errorsElem.EnumerateObject())
                    {
                        var messages = prop.Value.EnumerateArray().Select(x => x.GetString()).Where(x => x != null);
                        ModelState.AddModelError(prop.Name, string.Join("; ", messages));
                    }
                }
                else if (doc.RootElement.TryGetProperty("title", out var title))
                {
                    ModelState.AddModelError("", title.GetString() ?? content);
                }
                else
                {
                    ModelState.AddModelError("", content);
                }
            }
            catch
            {
                ModelState.AddModelError("", content);
            }

            await LoadClientsAndVehiclesAsync();
            return View(vm);
        }

        // GET: /Shipments/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var shipment = await _http.GetFromJsonAsync<ShipmentVM>($"api/Shipments/{id}");
            if (shipment is null) return NotFound();

            await LoadClientsAndVehiclesAsync();
            return View(shipment);
        }

        // POST: /Shipments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ShipmentVM vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsAndVehiclesAsync();
                return View(vm);
            }

            HttpResponseMessage response;
            try
            {
                // map VM to DTO to ensure API receives expected shape
                var dto = new ShipmentDto
                {
                    ClientId = vm.ClientId,
                    VehicleId = vm.VehicleId,
                    Origin = vm.Origin,
                    Destination = vm.Destination,
                    WeightKg = vm.WeightKg,
                    Status = vm.Status,
                    PickupDate = vm.PickupDate,
                    DeliveryDate = vm.DeliveryDate
                };

                response = await _http.PutAsJsonAsync($"api/Shipments/{id}", dto);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", "Unable to reach API: " + ex.Message);
                await LoadClientsAndVehiclesAsync();
                return View(vm);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Shipment updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            var content = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("errors", out var errorsElem))
                {
                    foreach (var prop in errorsElem.EnumerateObject())
                    {
                        var messages = prop.Value.EnumerateArray().Select(x => x.GetString()).Where(x => x != null);
                        ModelState.AddModelError(prop.Name, string.Join("; ", messages));
                    }
                }
                else if (doc.RootElement.TryGetProperty("title", out var title))
                {
                    ModelState.AddModelError("", title.GetString() ?? content);
                }
                else
                {
                    ModelState.AddModelError("", content);
                }
            }
            catch
            {
                ModelState.AddModelError("", content);
            }

            await LoadClientsAndVehiclesAsync();
            return View(vm);
        }

        // POST: /Shipments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _http.DeleteAsync($"api/Shipments/{id}");
            }
            catch
            {
                // ignore for now; could surface an error if needed
            }
            return RedirectToAction(nameof(Index));
        }
    }
}


//using Logistics.Infrastructure.Data;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Logistics.Mvc.Controllers
//{

//    public class ShipmentsController : Controller
//    {
//        private readonly LogisticsDbContext _db;
//        public ShipmentsController(LogisticsDbContext db) => _db = db;

//        public async Task<IActionResult> Index()
//        {
//            var data = await _db.Shipments.Include(s => s.Client).Include(s => s.Vehicle)
//                .Select(s => new ShipmentVM
//                {
//                    ShipmentId = s.ShipmentId,
//                    ClientName = s.Client.Name,
//                    VehicleReg = s.Vehicle != null ? s.Vehicle.RegistrationNumber : "-",
//                    Origin = s.Origin,
//                    Destination = s.Destination,
//                    Status = s.Status
//                }).ToListAsync();
//            return View(data);
//        }

//        [HttpGet] public IActionResult Create() => View(new ShipmentVM());
//        [HttpPost]
//        public async Task<IActionResult> Create(ShipmentVM vm)
//        {
//            if (!ModelState.IsValid) return View(vm);
//            _db.Shipments.Add(new Logistics.Domain.Entities.Shipment
//            {
//                ClientId = vm.ClientId,
//                VehicleId = vm.VehicleId,
//                Origin = vm.Origin,
//                Destination = vm.Destination,
//                WeightKg = vm.WeightKg,
//                Status = vm.Status
//            });
//            await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
//        }

//        [HttpGet]
//        public async Task<IActionResult> Edit(int id)
//        {
//            var s = await _db.Shipments.FindAsync(id);
//            if (s is null) return NotFound();
//            return View(new ShipmentVM { ShipmentId = s.ShipmentId, ClientId = s.ClientId, VehicleId = s.VehicleId, Origin = s.Origin, Destination = s.Destination, WeightKg = s.WeightKg, Status = s.Status });
//        }

//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, ShipmentVM vm)
//        {
//            var s = await _db.Shipments.FindAsync(id);
//            if (s is null) return NotFound();
//            s.ClientId = vm.ClientId; s.VehicleId = vm.VehicleId; s.Origin = vm.Origin; s.Destination = vm.Destination; s.WeightKg = vm.WeightKg; s.Status = vm.Status;
//            await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
//        }

//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var s = await _db.Shipments.FindAsync(id);
//            if (s != null) { _db.Shipments.Remove(s); await _db.SaveChangesAsync(); }
//            return RedirectToAction(nameof(Index));
//        }
//    }

//public class ShipmentVM
//{
//    public int ShipmentId { get; set; }
//    public int ClientId { get; set; }
//    public int? VehicleId { get; set; }
//    public string ClientName { get; set; } = "";
//    public string VehicleReg { get; set; } = "";
//    public string Origin { get; set; } = "";
//    public string Destination { get; set; } = "";
//    public int WeightKg { get; set; }
//    public string Status { get; set; } = "Planned";
//}
//}
