using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task<bool> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        if (product.ProductID <= 0)
            throw new ArgumentException("Valid Product ID is required for update.");

        return await repository.UpdateAsync(product, ct);
    }
}
