using Microsoft.AspNetCore.Mvc;
using Logistics.Api.DTOs;
using Logistics.Api.Services;

namespace Logistics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequestDto req)
        {
            var token = await _auth.ValidateUserAndGenerateTokenAsync(req.Username, req.Password);
            if (token == null) return Unauthorized(new { error = "Invalid credentials" });
            return Ok(new { token });
        }
    }
}
