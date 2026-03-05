using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int id, SaleStatus status, CancellationToken ct = default)
    {
        if (id <= 0)
            throw new ArgumentException("Valid Sale ID is required.");

        return await repository.UpdateStatusAsync(id, status, ct);
    }
}
