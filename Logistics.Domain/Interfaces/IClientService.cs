using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logistics.Domain.DTOs;
using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces
{
    public interface IClientService
    {
        Task<Client> CreateAsync(ClientDto dto);
        Task<Client?> GetAsync(int id);
        Task<IEnumerable<Client>> GetAllAsync();
        Task UpdateAsync(int id, ClientDto dto);
        Task DeleteAsync(int id);
    }
}