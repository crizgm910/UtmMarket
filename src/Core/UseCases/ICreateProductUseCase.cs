using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for creating a new product in the system.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation of a product.
    /// </summary>
    /// <returns>The generated identifier of the new product.</returns>
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
