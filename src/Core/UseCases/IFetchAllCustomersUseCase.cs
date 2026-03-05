using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Domain contract for fetching all customers.
/// </summary>
public interface IFetchAllCustomersUseCase
{
    Task<IEnumerable<Customer>> ExecuteAsync(CancellationToken cancellationToken = default);
}
