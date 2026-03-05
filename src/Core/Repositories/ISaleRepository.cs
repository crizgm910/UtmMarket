using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Criteria object for searching sales with business logic validation.
/// Uses C# 14 features for concise validation.
/// </summary>
public record SaleFilter(DateTime? StartDate = null, DateTime? EndDate = null, SaleStatus? Status = null, string? Folio = null)
{
    public DateTime? EndDate 
    { 
        get => field; 
        init => field = (value < StartDate) ? throw new ArgumentException("EndDate cannot be earlier than StartDate") : value; 
    } = EndDate;
}

/// <summary>
/// Defines the domain contract for Sale aggregate persistence.
/// Optimized for .NET 10 Native AOT and high-performance streaming.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// Implementation should handle aggregate hydration (Sale + Details) efficiently.
    /// </summary>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific sale aggregate by its unique database identifier.
    /// </summary>
    /// <returns>A hydrated Sale aggregate or null if not found.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales based on specified business criteria.
    /// </summary>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate including its line items.
    /// </summary>
    /// <param name="sale">The domain sale aggregate to persist.</param>
    /// <returns>The persisted sale aggregate with its generated Identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale aggregate and its associated details.
    /// </summary>
    /// <returns>True if the aggregate was successfully updated.</returns>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Specifically updates the status of a sale (e.g., Cancellation).
    /// </summary>
    Task<bool> UpdateStatusAsync(int id, SaleStatus status, CancellationToken cancellationToken = default);
}
