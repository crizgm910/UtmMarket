using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for identifying products with low stock levels based on a threshold.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Executes the search for low stock products.
    /// </summary>
    /// <param name="threshold">The maximum stock level to include.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A stream of products with stock less than or equal to the threshold.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default);
}
