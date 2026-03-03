using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Api.Services
{

    public class ClientService : IClientService
    {
        private readonly LogisticsDbContext _db;
        public ClientService(LogisticsDbContext db) => _db = db;

        public async Task<Client> CreateAsync(ClientDto dto)
        {
            var c = new Client { Name = dto.Name, ContactEmail = dto.ContactEmail, ContactPhone = dto.ContactPhone, Address = dto.Address };
            _db.Clients.Add(c);
            await _db.SaveChangesAsync();
            return c;
        }

        public Task<Client?> GetAsync(int id) => _db.Clients.FindAsync(id).AsTask();
        public Task<IEnumerable<Client>> GetAllAsync() => Task.FromResult<IEnumerable<Client>>(_db.Clients);

        public async Task UpdateAsync(int id, ClientDto dto)
        {
            var c = await _db.Clients.FindAsync(id) ?? throw new KeyNotFoundException("Client not found");
            c.Name = dto.Name; c.ContactEmail = dto.ContactEmail; c.ContactPhone = dto.ContactPhone; c.Address = dto.Address;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var c = await _db.Clients.FindAsync(id) ?? throw new KeyNotFoundException("Client not found");
            _db.Clients.Remove(c);
            await _db.SaveChangesAsync();
        }
    }
}