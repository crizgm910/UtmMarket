using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    Task<Product?> ExecuteAsync(int id, CancellationToken ct = default);
}
