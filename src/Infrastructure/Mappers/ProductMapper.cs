using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Mappers;

/// <summary>
/// Static mapper providing high-performance, bidirectional conversion between 
/// Infrastructure Models and Domain Entities.
/// Optimized for .NET 10 Native AOT and zero-reflection.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforms an Infrastructure Persistence Entity into a Domain Entity.
    /// </summary>
    /// <param name="entity">Source persistence entity.</param>
    /// <returns>A new instance of the Product Domain Entity.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));

        return new Product(
            entity.ProductoID,
            entity.Nombre,
            entity.SKU,
            entity.Marca ?? string.Empty,
            entity.Precio,
            entity.Stock
        );
    }

    /// <summary>
    /// Transforms a Domain Entity into an Infrastructure Persistence Entity.
    /// </summary>
    /// <param name="domain">Source domain entity.</param>
    /// <returns>A new instance of the Producto Infrastructure Model.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        if (domain is null) throw new ArgumentNullException(nameof(domain));

        return new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = string.IsNullOrWhiteSpace(domain.Brand) ? null : domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
