using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceOrders.Infrastructure.Common
{
    public class PaginationResult
    {
        public string Sql { get; set; } = string.Empty;
        public DynamicParameters Parameters { get; set; } = new DynamicParameters();
    }
}
