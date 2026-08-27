using Microsoft.Data.SqlClient;
using System.Data;

namespace BackVehiculos.Data
{
    public class DataContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public DataContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
