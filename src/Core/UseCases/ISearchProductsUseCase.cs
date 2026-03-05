using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for searching products based on specific criteria.
/// </summary>
public interface ISearchProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
