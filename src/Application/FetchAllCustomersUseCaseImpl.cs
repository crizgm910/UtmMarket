using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

/// <summary>
/// Implementation of the FetchAllCustomersUseCase.
/// </summary>
public class FetchAllCustomersUseCaseImpl(ICustomerRepository customerRepository) : IFetchAllCustomersUseCase
{
    private readonly ICustomerRepository _customerRepository = customerRepository;

    public async Task<IEnumerable<Customer>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return await _customerRepository.GetAllAsync(cancellationToken);
    }
}
