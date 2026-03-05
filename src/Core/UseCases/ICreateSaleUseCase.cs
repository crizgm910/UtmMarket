using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for creating and persisting a new sale transaction.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Orchestrates the logic to create a new sale.
    /// </summary>
    /// <param name="sale">The domain sale aggregate to persist.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The persisted sale aggregate with its assigned identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
