using System;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data.Entity.Infrastructure;

namespace InfrastructureLMS.Data
{
    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        // IDbConnectionFactory from EF6 expects: DbConnection CreateConnection(string nameOrConnectionString)
        public DbConnection CreateConnection(string nameOrConnectionString)
        {
            // If caller provided a full connection string (contains '='), use it. Otherwise fall back to the configured one.
            var cs = string.IsNullOrWhiteSpace(nameOrConnectionString)
                ? _connectionString
                : (nameOrConnectionString.Contains("=") ? nameOrConnectionString : _connectionString);

            return new SqlConnection(cs);
        }
    }
}