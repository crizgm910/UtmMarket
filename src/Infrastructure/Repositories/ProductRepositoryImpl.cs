using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Data.SqlClient;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Data;
using UtmMarket.Infrastructure.Mappers;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Repositories;

/// <summary>
/// Native AOT compatible implementation of the Product Repository.
/// Uses manual SqlDataReader mapping to avoid reflection and dynamic IL generation.
/// </summary>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapReaderToEntity(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapReaderToEntity(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sqlBuilder = new StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sqlBuilder.Append(" AND Nombre LIKE @name");
            parameters.Add(new SqlParameter("@name", $"%{filter.Name}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sqlBuilder.Append(" AND SKU = @sku");
            parameters.Add(new SqlParameter("@sku", filter.SKU));
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sqlBuilder.Append(" AND Marca = @brand");
            parameters.Add(new SqlParameter("@brand", filter.Brand));
        }

        if (filter.MinPrice.HasValue)
        {
            sqlBuilder.Append(" AND Precio >= @minPrice");
            parameters.Add(new SqlParameter("@minPrice", filter.MinPrice.Value));
        }

        if (filter.MaxPrice.HasValue)
        {
            sqlBuilder.Append(" AND Precio <= @maxPrice");
            parameters.Add(new SqlParameter("@maxPrice", filter.MaxPrice.Value));
        }

        if (filter.MinStock.HasValue)
        {
            sqlBuilder.Append(" AND Stock >= @minStock");
            parameters.Add(new SqlParameter("@minStock", filter.MinStock.Value));
        }

        using var command = new SqlCommand(sqlBuilder.ToString(), connection);
        command.Parameters.AddRange([.. parameters]);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapReaderToEntity(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();
        
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            UPDATE Producto 
            SET Nombre = @Nombre, SKU = @SKU, Marca = @Marca, Precio = @Precio, Stock = @Stock
            WHERE ProductoID = @ProductoID";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@ProductoID", entity.ProductoID);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "UPDATE Producto SET Stock = @Stock WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@Stock", newStock);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async IAsyncEnumerable<Product> GetLowStockAsync(int threshold, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE Stock <= @threshold";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@threshold", threshold);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapReaderToEntity(reader).ToDomain();
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "DELETE FROM Producto WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    /// <summary>
    /// Manual mapping from SqlDataReader to ProductoEntity.
    /// This is the key to Native AOT compatibility as it avoids reflection.
    /// </summary>
    private static ProductoEntity MapReaderToEntity(SqlDataReader reader)
    {
        var entity = new ProductoEntity(
            reader.GetInt32(reader.GetOrdinal("ProductoID")),
            reader.GetString(reader.GetOrdinal("SKU"))
        )
        {
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };

        return entity;
    }
}
