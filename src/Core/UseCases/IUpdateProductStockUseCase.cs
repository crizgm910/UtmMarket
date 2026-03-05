namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for performing an atomic stock update for a product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <returns>True if the stock update was successful.</returns>
    Task<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default);
}
