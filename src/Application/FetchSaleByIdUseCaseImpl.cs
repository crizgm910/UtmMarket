using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public async Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        return await repository.GetByIdAsync(id, ct);
    }
}
