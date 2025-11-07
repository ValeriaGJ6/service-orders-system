using Dapper;
using Npgsql;
using Oracle.ManagedDataAccess.Client;
using ServiceOrders.Infrastructure.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServiceOrders.Infrastructure.Common
{
    public class PaginationHelper
    {
        private const int MaxPageSize = 1000;
        private const int DefaultPageSize = 10;

        public PaginationResult BuildPaginatedQuery(IDbConnection connection, string baseQuery, int skip, int take, string orderByColumn = "id")
        {
            ValidatePaginationParameters(skip, take);

            if (string.IsNullOrWhiteSpace(baseQuery))
                throw new ArgumentException("Base query cannot be null or empty", nameof(baseQuery));

            baseQuery = baseQuery.TrimEnd().TrimEnd(';');

            var result = connection switch
            {
                NpgsqlConnection => BuildPostgreSQLPagination(baseQuery, skip, take, orderByColumn),
                OracleConnection => BuildOraclePagination(baseQuery, skip, take, orderByColumn),
                _ => throw new NotSupportedException(
                    $"Database type '{connection.GetType().Name}' is not supported for pagination. " +
                    $"Supported types: {nameof(NpgsqlConnection)}, {nameof(OracleConnection)}")
            };

            return result;
        }

        public void ValidatePaginationParameters(int skip, int take)
        {
            if (skip < 0)
                throw new ArgumentException("Skip cannot be negative", nameof(skip));

            if (take <= 0)
                throw new ArgumentException("Take must be greater than zero", nameof(take));

            if (take > MaxPageSize)
                throw new ArgumentException($"Take cannot exceed {MaxPageSize}. Requested: {take}", nameof(take));
        }

        #region PostgreSQL

        /// <summary>
        /// Builds PostgreSQL pagination using LIMIT and OFFSET
        /// Syntax: LIMIT {take} OFFSET {skip}
        /// </summary>
        private PaginationResult BuildPostgreSQLPagination(string baseQuery, int skip, int take, string orderByColumn)
        {
            var sql = $@"{baseQuery} ORDER BY {orderByColumn} OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            var parameters = new DynamicParameters();
            parameters.Add("Offset", skip);
            parameters.Add("PageSize", take);

            return new PaginationResult { Sql = sql, Parameters = parameters };
        }

        #endregion

        #region Oracle

        /// <summary>
        /// Builds Oracle 12c+ pagination using OFFSET and FETCH
        /// Syntax: OFFSET {skip} ROWS FETCH NEXT {take} ROWS ONLY
        /// </summary>
        private PaginationResult BuildOraclePagination(string baseQuery, int skip, int take, string orderByColumn)
        {
            var sql = $@"
                SELECT * FROM (
                    SELECT c.*, ROWNUM rnum FROM ({baseQuery} ORDER BY {orderByColumn}) c
                    WHERE ROWNUM <= :Offset + :PageSize
                )
                WHERE rnum > :Offset";

            var parameters = new DynamicParameters();
            parameters.Add("Offset", skip);
            parameters.Add("PageSize", take);

            return new PaginationResult { Sql = sql, Parameters = parameters };
        }

        #endregion
    }
}