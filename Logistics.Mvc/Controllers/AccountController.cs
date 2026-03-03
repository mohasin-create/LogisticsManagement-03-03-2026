using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Logistics.Domain.DTOs;

namespace Logistics.Mvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _factory;
        public AccountController(IHttpClientFactory factory) => _factory = factory;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl)
        {
            var client = _factory.CreateClient("LogisticsApi");
            var resp = await client.PostAsJsonAsync("api/Auth/login", new AuthRequestDto { Username = username, Password = password });
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid login");
                return View();
            }
            var auth = await resp.Content.ReadFromJsonAsync<AuthResponseDto>();
            string token = auth?.Token ?? string.Empty;
            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Invalid login");
                return View();
            }
            // set cookie
            Response.Cookies.Append("ApiToken", token, new CookieOptions { HttpOnly = true, Secure = true });
            if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("ApiToken");
            return RedirectToAction("Index", "Home");
        }
    }
}
