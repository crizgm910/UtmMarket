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
/// Native AOT compatible implementation of the Sale Repository.
/// Uses manual SqlDataReader mapping and sequential fetching to avoid N+1 and reflection.
/// </summary>
public class SaleRepositoryImpl(IDbConnectionFactory connectionFactory, IProductRepository productRepository) : ISaleRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;
    private readonly IProductRepository _productRepository = productRepository;

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sales = new List<VentaEntity>();
        const string sqlSales = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta";
        using (var cmd = new SqlCommand(sqlSales, connection))
        using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                sales.Add(MapVentaReader(reader));
            }
        }

        if (sales.Count == 0) yield break;

        var details = new List<DetalleVentaEntity>();
        const string sqlDetails = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta";
        using (var cmd = new SqlCommand(sqlDetails, connection))
        using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                details.Add(MapDetalleReader(reader));
            }
        }

        var products = new Dictionary<int, Product>();
        await foreach (var p in _productRepository.GetAllAsync(cancellationToken))
        {
            products[p.ProductID] = p;
        }

        var detailsLookup = details.ToLookup(d => d.VentaID);

        foreach (var saleEntity in sales)
        {
            yield return saleEntity.ToDomain(detailsLookup[saleEntity.VentaID], products);
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        VentaEntity? saleEntity = null;
        const string sqlSale = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE VentaID = @id";
        using (var cmd = new SqlCommand(sqlSale, connection))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                saleEntity = MapVentaReader(reader);
            }
        }

        if (saleEntity == null) return null;

        var details = new List<DetalleVentaEntity>();
        const string sqlDetails = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID = @id";
        using (var cmd = new SqlCommand(sqlDetails, connection))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                details.Add(MapDetalleReader(reader));
            }
        }

        var productIds = details.Select(d => d.ProductoID).Distinct();
        var products = new Dictionary<int, Product>();
        foreach (var pid in productIds)
        {
            var p = await _productRepository.GetByIdAsync(pid, cancellationToken);
            if (p != null) products[pid] = p;
        }

        return saleEntity.ToDomain(details, products);
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sqlBuilder = new StringBuilder("SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sqlBuilder.Append(" AND Folio = @folio");
            parameters.Add(new SqlParameter("@folio", filter.Folio));
        }

        if (filter.StartDate.HasValue)
        {
            sqlBuilder.Append(" AND FechaVenta >= @start");
            parameters.Add(new SqlParameter("@start", filter.StartDate.Value));
        }

        if (filter.EndDate.HasValue)
        {
            sqlBuilder.Append(" AND FechaVenta <= @end");
            parameters.Add(new SqlParameter("@end", filter.EndDate.Value));
        }

        if (filter.Status.HasValue)
        {
            byte statusValue = filter.Status.Value switch
            {
                SaleStatus.Pending => 1,
                SaleStatus.Completed => 2,
                SaleStatus.Cancelled => 3,
                _ => 1
            };
            sqlBuilder.Append(" AND Estatus = @status");
            parameters.Add(new SqlParameter("@status", statusValue));
        }

        var sales = new List<VentaEntity>();
        using (var cmd = new SqlCommand(sqlBuilder.ToString(), connection))
        {
            cmd.Parameters.AddRange([.. parameters]);
            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                sales.Add(MapVentaReader(reader));
            }
        }

        if (sales.Count == 0) yield break;

        // Fetch details for found sales to avoid N+1
        var saleIds = sales.Select(s => s.VentaID).ToList();
        var details = new List<DetalleVentaEntity>();
        
        // Simplified batch fetch - for very large IDs list, consider a Table Valued Parameter
        var idsList = string.Join(",", saleIds);
        var sqlDetails = $"SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID IN ({idsList})";
        
        using (var cmd = new SqlCommand(sqlDetails, connection))
        using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                details.Add(MapDetalleReader(reader));
            }
        }

        var products = new Dictionary<int, Product>();
        await foreach (var p in _productRepository.GetAllAsync(cancellationToken))
        {
            products[p.ProductID] = p;
        }

        var detailsLookup = details.ToLookup(d => d.VentaID);

        foreach (var saleEntity in sales)
        {
            yield return saleEntity.ToDomain(detailsLookup[saleEntity.VentaID], products);
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlSale = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@Folio, @FechaVenta, @TotalArticulos, @TotalVenta, @Estatus);
                SELECT SCOPE_IDENTITY();";

            var ventaEntity = sale.ToEntity();
            int ventaId;

            using (var cmd = new SqlCommand(sqlSale, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
                cmd.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
                cmd.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
                cmd.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
                cmd.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);

                var result = await cmd.ExecuteScalarAsync(cancellationToken);
                ventaId = Convert.ToInt32(result);
            }

            const string sqlDetail = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle)";

            const string sqlUpdateStock = "UPDATE Producto SET Stock = Stock - @Cantidad WHERE ProductoID = @ProductoID";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(ventaId);
                
                // Insert Detail
                using (var cmdDetail = new SqlCommand(sqlDetail, connection, transaction))
                {
                    cmdDetail.Parameters.AddWithValue("@VentaID", ventaId);
                    cmdDetail.Parameters.AddWithValue("@ProductoID", detailEntity.ProductoID);
                    cmdDetail.Parameters.AddWithValue("@PrecioUnitario", detailEntity.PrecioUnitario);
                    cmdDetail.Parameters.AddWithValue("@Cantidad", detailEntity.Cantidad);
                    cmdDetail.Parameters.AddWithValue("@TotalDetalle", detailEntity.TotalDetalle);
                    await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
                }

                // Update Stock
                using (var cmdStock = new SqlCommand(sqlUpdateStock, connection, transaction))
                {
                    cmdStock.Parameters.AddWithValue("@Cantidad", detailEntity.Cantidad);
                    cmdStock.Parameters.AddWithValue("@ProductoID", detailEntity.ProductoID);
                    await cmdStock.ExecuteNonQueryAsync(cancellationToken);
                }
            }

            transaction.Commit();
            return (await GetByIdAsync(ventaId, cancellationToken))!;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        // Implementation for full update (usually complex due to line items changes)
        // Simplified version: Update header and replace details.
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlUpdateVenta = @"
                UPDATE Venta 
                SET Folio = @Folio, FechaVenta = @FechaVenta, TotalArticulos = @TotalArticulos, 
                    TotalVenta = @TotalVenta, Estatus = @Estatus
                WHERE VentaID = @VentaID";

            var ventaEntity = sale.ToEntity();
            using (var cmd = new SqlCommand(sqlUpdateVenta, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@VentaID", ventaEntity.VentaID);
                cmd.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
                cmd.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
                cmd.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
                cmd.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
                cmd.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            // Remove existing details
            const string sqlDeleteDetails = "DELETE FROM DetalleVenta WHERE VentaID = @VentaID";
            using (var cmd = new SqlCommand(sqlDeleteDetails, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@VentaID", sale.SaleID);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            // Add new details
            const string sqlInsertDetail = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle)";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(sale.SaleID);
                using var cmd = new SqlCommand(sqlInsertDetail, connection, transaction);
                cmd.Parameters.AddWithValue("@VentaID", sale.SaleID);
                cmd.Parameters.AddWithValue("@ProductoID", detailEntity.ProductoID);
                cmd.Parameters.AddWithValue("@PrecioUnitario", detailEntity.PrecioUnitario);
                cmd.Parameters.AddWithValue("@Cantidad", detailEntity.Cantidad);
                cmd.Parameters.AddWithValue("@TotalDetalle", detailEntity.TotalDetalle);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, SaleStatus status, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "UPDATE Venta SET Estatus = @status WHERE VentaID = @id";
        byte statusValue = status switch
        {
            SaleStatus.Pending => 1,
            SaleStatus.Completed => 2,
            SaleStatus.Cancelled => 3,
            _ => 1
        };

        using var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@status", statusValue);

        var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    private static VentaEntity MapVentaReader(SqlDataReader reader)
    {
        return new VentaEntity(
            reader.GetInt32(reader.GetOrdinal("VentaID")),
            reader.GetString(reader.GetOrdinal("Folio"))
        )
        {
            FechaVenta = reader.GetDateTime(reader.GetOrdinal("FechaVenta")),
            TotalArticulos = reader.GetInt32(reader.GetOrdinal("TotalArticulos")),
            TotalVenta = reader.GetDecimal(reader.GetOrdinal("TotalVenta")),
            Estatus = reader.GetByte(reader.GetOrdinal("Estatus"))
        };
    }

    private static DetalleVentaEntity MapDetalleReader(SqlDataReader reader)
    {
        return new DetalleVentaEntity(reader.GetInt32(reader.GetOrdinal("DetalleID")))
        {
            VentaID = reader.GetInt32(reader.GetOrdinal("VentaID")),
            ProductoID = reader.GetInt32(reader.GetOrdinal("ProductoID")),
            PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
            Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
            TotalDetalle = reader.GetDecimal(reader.GetOrdinal("TotalDetalle"))
        };
    }
}
