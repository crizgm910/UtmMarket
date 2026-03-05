using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for updating the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Atomically updates the status of a sale transaction.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="status">The new business status.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>True if the status was successfully updated.</returns>
    Task<bool> ExecuteAsync(int id, SaleStatus status, CancellationToken ct = default);
}
