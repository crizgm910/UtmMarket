using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

public class CreateSaleUseCaseImpl(ISaleRepository saleRepository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default)
    {
        if (sale.Details is null || sale.Details.Count == 0)
            throw new ArgumentException("A sale must have at least one detail line.");

        // Preliminary stock verification before starting the transaction
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.Product.ProductID, ct);
            if (product == null)
                throw new InvalidOperationException($"Product {detail.Product.ProductID} not found.");
                
            if (product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Requested: {detail.Quantity}, Available: {product.Stock}");
        }

        // The repository now handles Sale + Details + Stock deduction in a single transaction
        return await saleRepository.AddAsync(sale, ct);
    }
}
