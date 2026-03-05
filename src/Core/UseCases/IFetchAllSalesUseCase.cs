using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving all sales records from the store.
/// Optimized for high-performance streaming using IAsyncEnumerable.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the retrieval of all sales.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A stream of Sale domain aggregates.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
