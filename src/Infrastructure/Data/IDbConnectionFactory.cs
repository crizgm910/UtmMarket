using System.Data;

namespace UtmMarket.Infrastructure.Data;

/// <summary>
/// Contract for creating and managing database connections.
/// Ensures that the persistence layer can obtain connections without knowing the specific provider.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates a new instance of a database connection.
    /// </summary>
    /// <returns>An initialized and ready-to-use IDbConnection.</returns>
    IDbConnection CreateConnection();
}
