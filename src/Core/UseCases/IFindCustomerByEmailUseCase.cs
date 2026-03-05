using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for finding a customer by their email address.
/// </summary>
public interface IFindCustomerByEmailUseCase
{
    Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default);
}
