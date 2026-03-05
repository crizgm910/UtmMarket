using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for fetching a specific sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the lookup for a specific sale.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A hydrated Sale aggregate or null if not found.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default);
}
