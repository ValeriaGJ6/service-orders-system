using ServiceOrders.Domain.Entities;
using ServiceOrders.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Application.Services
{
    public class ClienteService
    {
        private readonly IRepository<Client> _clientRepository;

        public ClienteService(IRepository<Client> clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync(int pageNumber = 1, int pageSize = 10)
        {
            return await _clientRepository.GetAllAsync(pageNumber, pageSize);
        }

        public async Task<IEnumerable<Client>> GetClientsByFilterAsync(Client filter, int pageNumber = 1, int pageSize = 10)
        {
            return await _clientRepository.GetByFilterAsync(filter, pageNumber, pageSize);
        }

        public async Task<int> CreateClientAsync(Client client)
        {
            return await _clientRepository.CreateAsync(client);
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            return await _clientRepository.UpdateAsync(client);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            return await _clientRepository.DeleteAsync(id);
        }
    }
}
