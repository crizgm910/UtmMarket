using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for registering a new customer.
/// </summary>
public interface IRegisterCustomerUseCase
{
    Task<int> ExecuteAsync(Customer customer, CancellationToken ct = default);
}
