using Dapper;
using ServiceOrders.Domain.Entities;
using ServiceOrders.Application.Interfaces.DbContext;
using ServiceOrders.Application.Interfaces.Repositories;
using ServiceOrders.Infrastructure.Common;
using System.Text;

namespace ServiceOrders.Infrastructure.Repositories
{
    public class ClientRepository : IRepository<Client>
    {
        private readonly IDbConnectionFactory _factory;
        private readonly PaginationHelper _paginationHelper;

        public ClientRepository(IDbConnectionFactory factory, PaginationHelper paginationHelper)
        {
            _factory = factory;
            _paginationHelper = paginationHelper;
        }

        public async Task<IEnumerable<Client>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            int skip = (pageNumber - 1) * pageSize;
            _paginationHelper.ValidatePaginationParameters(skip, pageSize);

            using var conn = _factory.CreateConnection();

            var query = @"
            SELECT 
                id,
                full_name AS ""FullName"",
                document_number AS ""DocumentNumber"",
                address AS ""Address"",
                phone AS ""Phone""
            FROM clients";
            var paginatedQuery = _paginationHelper.BuildPaginatedQuery(conn, query, skip, pageSize);
            
            return await conn.QueryAsync<Client>(paginatedQuery.Sql, paginatedQuery.Parameters);
        }
        
        public async Task<IEnumerable<Client>> GetByFilterAsync<TFilter>(TFilter filter, int pageNumber = 1, int pageSize = 10)
        {
            var skip = (pageNumber - 1) * pageSize;
            _paginationHelper.ValidatePaginationParameters(skip, pageSize);

            using var conn = _factory.CreateConnection();
            var sqlBuilder = new StringBuilder("SELECT * FROM clients WHERE 1=1");
            var parameters = new DynamicParameters();
            if (filter is Client clientFilter)
            {
                if (!string.IsNullOrWhiteSpace(clientFilter.FullName))
                {
                    sqlBuilder.Append(" AND full_name ILIKE @FullName");
                    parameters.Add("FullName", $"%{clientFilter.FullName}%");
                }
                if (!string.IsNullOrWhiteSpace(clientFilter.DocumentNumber))
                {
                    sqlBuilder.Append(" AND document_number = @DocumentNumber");
                    parameters.Add("DocumentNumber", clientFilter.DocumentNumber);
                }
                if (!string.IsNullOrWhiteSpace(clientFilter.Address))
                {
                    sqlBuilder.Append(" AND address ILIKE @Address");
                    parameters.Add("Address", $"%{clientFilter.Address}%");
                }
                if (!string.IsNullOrWhiteSpace(clientFilter.Phone))
                {
                    sqlBuilder.Append(" AND phone = @Phone");
                    parameters.Add("Phone", clientFilter.Phone);
                }
            }
            var paginatedQuery = _paginationHelper.BuildPaginatedQuery(conn, sqlBuilder.ToString(), skip, pageSize, "id");

            return await conn.QueryAsync<Client>(paginatedQuery.Sql, paginatedQuery.Parameters);
        }

        public async Task<int> CreateAsync(Client entity)
        {
            using var conn = _factory.CreateConnection();
            var sql = @"
                INSERT INTO clients (full_name, document_number, address, phone)
                VALUES (@FullName, @DocumentNumber, @Address, @Phone)
                RETURNING id;
            ";
            return await conn.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Client entity)
        {
            using var conn = _factory.CreateConnection();
            var sql = @"
                UPDATE clients
                SET full_name = @FullName,
                    document_number = @DocumentNumber,
                    address = @Address,
                    phone = @Phone
                WHERE id = @Id;
            ";
            var result = await conn.ExecuteAsync(sql, entity);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            var sql = "DELETE FROM clients WHERE id = @Id;";
            var result = await conn.ExecuteAsync(sql, new { Id = id });
            return result > 0;
        }
    }
}