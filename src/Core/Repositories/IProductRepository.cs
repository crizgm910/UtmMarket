using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Criteria object for searching products without using reflection or Expressions.
/// Optimized for Native AOT and predictable performance.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MinStock = null
);

/// <summary>
/// Defines the domain contract for Product persistence operations.
/// This interface is strictly tied to the Domain Layer.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves all products from the store as an asynchronous stream.
    /// Superior for high-volume data without blocking memory.
    /// </summary>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific product by its unique database identifier.
    /// </summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for products based on specific criteria.
    /// Returns an asynchronous stream of results.
    /// </summary>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new product into the system.
    /// </summary>
    /// <returns>The generated ID for the new product.</returns>
    Task<int> AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product's information.
    /// </summary>
    /// <returns>True if the update was successful.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically updates only the stock level of a product.
    /// </summary>
    /// <returns>True if the stock was successfully updated.</returns>
    Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves products with stock less than or equal to the specified threshold.
    /// Optimized for streaming with IAsyncEnumerable.
    /// </summary>
    IAsyncEnumerable<Product> GetLowStockAsync(int threshold, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a product from the catalog.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
