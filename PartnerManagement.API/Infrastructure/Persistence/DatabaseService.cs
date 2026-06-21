using System.Data;
using Microsoft.Data.SqlClient;
using PartnerManagement.API.Application.Interfaces;

namespace PartnerManagement.API.Infrastructure.Persistence
{
    /// <summary>
    /// SQL Server database connection provider
    /// </summary>
    public class DatabaseService : IDatabase
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
