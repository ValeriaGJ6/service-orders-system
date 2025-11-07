using ServiceOrders.Domain.Entities;
using ServiceOrders.Application.Interfaces.DbContext;
using ServiceOrders.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Infrastructure.Repositories
{
    public class TechnicianRepository : IRepository<Technician>
    {
        private readonly IDbConnectionFactory _factory;

        public TechnicianRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public Task<IEnumerable<Technician>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            throw new NotImplementedException();
        }
        
        public Task<IEnumerable<Technician>> GetByFilterAsync<TFilter>(TFilter filter, int pageNumber = 1, int pageSize = 10)
        {
            throw new NotImplementedException();
        }

        public Task<int> CreateAsync(Technician entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Technician entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
