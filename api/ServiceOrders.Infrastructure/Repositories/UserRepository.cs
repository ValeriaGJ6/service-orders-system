using Dapper;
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
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _factory;

        public UserRepository(IDbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var conn = _factory.CreateConnection();
            var sql = @"
            SELECT 
                id,
                username AS ""Username"",
                password_hash AS ""PasswordHash"",
                full_name AS ""FullName"",
                is_active AS ""IsActive""
            FROM users WHERE username = @Username";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }
    }
}
