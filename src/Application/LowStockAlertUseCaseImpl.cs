using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

/// <summary>
/// Implementation of the Low Stock Alert use case.
/// </summary>
public class LowStockAlertUseCaseImpl(IProductRepository repository) : ILowStockAlertUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default)
    {
        if (threshold < 0)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold cannot be negative.");

        return repository.GetLowStockAsync(threshold, cancellationToken);
    }
}
