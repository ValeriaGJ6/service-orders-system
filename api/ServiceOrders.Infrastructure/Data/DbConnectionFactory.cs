using Npgsql;
using Oracle.ManagedDataAccess.Client;
using ServiceOrders.Application.Interfaces.DbContext;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Infrastructure.Data
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        private readonly string _dbProvider;

        public DbConnectionFactory(string connectionString, string dbProvider)
        {
            _connectionString = connectionString;
            _dbProvider = dbProvider;
        }

        public IDbConnection CreateConnection()
        {
            return _dbProvider switch
            {
                "PostgreSQL" => new NpgsqlConnection(_connectionString),
                "Oracle" => new OracleConnection(_connectionString),
                _ => throw new NotSupportedException($"Provider {_dbProvider} is not supported")
            };
        }
    }
}
