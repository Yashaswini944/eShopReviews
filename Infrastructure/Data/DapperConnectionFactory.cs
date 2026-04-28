using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data
{
    public class DapperConnectionFactory
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionStringName;

        public DapperConnectionFactory(IConfiguration configuration, string connectionStringName = "DefaultConnection")
        {
            _configuration = configuration;
            _connectionStringName = connectionStringName;
        }

        public IDbConnection CreateConnection()
        {
            var connectionString = _configuration.GetConnectionString(_connectionStringName);
            return new SqlConnection(connectionString);
        }
    }
}
