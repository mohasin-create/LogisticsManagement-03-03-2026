using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Logistics.Infrastructure.Data;
using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Api.Services
{
    public interface IAuthService
    {
        Task<string?> ValidateUserAndGenerateTokenAsync(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly LogisticsDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(LogisticsDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<string?> ValidateUserAndGenerateTokenAsync(string username, string password)
        {
            var hash = password;
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == hash);
            if (user == null) return null;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Key"] ?? string.Empty));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.TryParse(_config["JwtSettings:ExpireMinutes"], out var m) ? m : 60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string ComputeSha256Hash(string raw)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            var sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
