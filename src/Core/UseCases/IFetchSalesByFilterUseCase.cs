using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for searching sales based on domain-driven criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the filtered search of sales.
    /// </summary>
    /// <param name="filter">The criteria object containing search parameters.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A stream of Sale domain aggregates matching the criteria.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
