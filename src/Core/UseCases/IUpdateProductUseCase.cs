using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's catalog information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <returns>True if the update was successful.</returns>
    Task<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
