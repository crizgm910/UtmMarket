using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class RegisterCustomerUseCaseImpl(ICustomerRepository repository) : IRegisterCustomerUseCase
{
    public async Task<int> ExecuteAsync(Customer customer, CancellationToken ct = default)
    {
        var existing = await repository.GetByEmailAsync(customer.Email, ct);
        if (existing != null)
            throw new InvalidOperationException($"A customer with email {customer.Email} is already registered.");

        return await repository.AddAsync(customer, ct);
    }
}
