
using Dapper;
using Microsoft.Data.SqlClient;
using Employee.Service;
using System.Data;

namespace EmployeeManagementSystem.DBHelperService
{
    public class DbHelper : IDbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MyConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'MyConnection' was not found.");
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Get Multiple Records
        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            try
            {
                using var connection = CreateConnection();

                var result = await connection.QueryAsync<T>(
                    sql,
                    parameters,
                    commandType: commandType);

                return result.ToList();
            }
            catch
            {
                throw;
            }
        }

        // Get Single Record
        public async Task<T?> QuerySingleAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            try
            {
                using var connection = CreateConnection();

                return await connection.QueryFirstOrDefaultAsync<T>(
                    sql,
                    parameters,
                    commandType: commandType);
            }
            catch
            {
                throw;
            }
        }

        // Insert, Update, Delete
        public async Task<int> ExecuteAsync(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            try
            {
                using var connection = CreateConnection();

                return await connection.ExecuteAsync(
                    sql,
                    parameters,
                    commandType: commandType);
            }
            catch
            {
                throw;
            }
        }
    }
}
