using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CQRS.Infrastructure.Context
{
    public class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration, string context)
        {
            _connectionString = configuration.GetConnectionString(context);
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
