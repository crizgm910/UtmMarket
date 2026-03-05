using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default)
    {
        if (id <= 0)
            throw new ArgumentException("Valid Product ID is required.");
            
        if (newStock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        return await repository.UpdateStockAsync(id, newStock, ct);
    }
}
