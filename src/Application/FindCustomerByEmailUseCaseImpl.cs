using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class FindCustomerByEmailUseCaseImpl(ICustomerRepository repository) : IFindCustomerByEmailUseCase
{
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required for search.");

        return await repository.GetByEmailAsync(email, ct);
    }
}
