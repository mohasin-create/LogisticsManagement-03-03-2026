using Logistics.Domain.DTOs;
using Logistics.Infrastructure.Data;
using Logistics.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;
using System.Linq;

namespace Logistics.Mvc.Controllers
{
    public class ClientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ClientsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LogisticsApiWithAuth");
        }

        // GET: /Clients
        public async Task<IActionResult> Index()
        {
            var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/Clients");
            return View(clients);
        }

        // GET: /Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/Clients/{id}");
            if (client == null)
                return NotFound();

            return View(client);
        }

        // GET: /Clients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/Clients/{id}");
            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: /Clients/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, ClientDto client)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Clients/{id}", client);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(client);
        }

        // GET: /Clients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _httpClient.GetFromJsonAsync<ClientDto>($"api/Clients/{id}");
            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: /Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Clients/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return Problem("Unable to delete client");
        }

        // GET: /Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Clients/Create
        [HttpPost]
        public async Task<IActionResult> Create(ClientDto client)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Clients", client);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(client);
        }
    }
}