using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace UtmMarket.Infrastructure.Data;

/// <summary>
/// Configuration options for the database connection.
/// Uses C# 14 'field' keyword for robust validation.
/// </summary>
public class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string DefaultConnection
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Connection string cannot be empty.");
            
            // Basic validation for SQL Server connection string
            if (!value.Contains("data source", StringComparison.OrdinalIgnoreCase) && 
                !value.Contains("server", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid connection string format.");

            field = value;
        }
    } = string.Empty;
}

/// <summary>
/// Implementation of IDbConnectionFactory for SQL Server.
/// Optimized for high performance and Native AOT.
/// </summary>
public class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private readonly string _connectionString = options.Value.DefaultConnection;

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
