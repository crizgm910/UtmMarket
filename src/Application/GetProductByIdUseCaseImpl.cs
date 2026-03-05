using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public async Task<Product?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        return await repository.GetByIdAsync(id, ct);
    }
}
