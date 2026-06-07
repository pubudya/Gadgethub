using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GadgetHubAPI.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> InitializeDatabaseAsync()
        {
            try
            {
                // Test connection first
                if (!await TestConnectionAsync())
                {
                    return false;
                }

                // Check if database exists
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Check if Customers table exists
                var checkTableQuery = @"
                    SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_NAME = 'Customers'";

                using var checkCommand = new SqlCommand(checkTableQuery, connection);
                var tableExists = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                if (tableExists == 0)
                {
                    Console.WriteLine("Database tables not found. Please run the database creation script.");
                    return false;
                }

                Console.WriteLine("Database connection successful and tables exist.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization failed: {ex.Message}");
                return false;
            }
        }
    }
} 