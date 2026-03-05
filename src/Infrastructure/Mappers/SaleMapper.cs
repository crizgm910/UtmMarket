using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Mappers;

/// <summary>
/// Static mapper providing high-performance, bidirectional conversion for Sales aggregates.
/// Optimized for .NET 10 Native AOT and zero-reflection.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Transforms an Infrastructure VentaEntity into a Domain Sale Aggregate.
    /// Requires a map of products to resolve the domain objects within the details.
    /// </summary>
    /// <param name="entity">Source persistence entity.</param>
    /// <param name="details">Collection of detail entities associated with the sale.</param>
    /// <param name="products">Dictionary of pre-mapped domain products keyed by their ID.</param>
    /// <returns>A fully hydrated Sale domain aggregate.</returns>
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<DetalleVentaEntity> details, Dictionary<int, Product> products)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        if (details is null) throw new ArgumentNullException(nameof(details));

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = entity.Estatus switch
            {
                1 => SaleStatus.Pending,
                2 => SaleStatus.Completed,
                3 => SaleStatus.Cancelled,
                _ => SaleStatus.Pending
            }
        };

        foreach (var detailEntity in details)
        {
            if (products.TryGetValue(detailEntity.ProductoID, out var product))
            {
                // We recreate the detail. Note: Domain constructor captures price from product.
                // If historical price is different, domain might need adjustment, 
                // but we follow current domain structure.
                sale.AddDetail(product, detailEntity.Cantidad);
            }
        }

        return sale;
    }

    /// <summary>
    /// Transforms a Domain Sale into an Infrastructure VentaEntity.
    /// </summary>
    public static VentaEntity ToEntity(this Sale domain)
    {
        if (domain is null) throw new ArgumentNullException(nameof(domain));

        return new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale,
            Estatus = domain.Status switch
            {
                SaleStatus.Pending => 1,
                SaleStatus.Completed => 2,
                SaleStatus.Cancelled => 3,
                _ => 1
            }
        };
    }

    /// <summary>
    /// Transforms a Domain SaleDetail into an Infrastructure DetalleVentaEntity.
    /// </summary>
    public static DetalleVentaEntity ToEntity(this SaleDetail domain, int saleId)
    {
        if (domain is null) throw new ArgumentNullException(nameof(domain));

        return new DetalleVentaEntity(0) // Detail ID is usually identity
        {
            VentaID = saleId,
            ProductoID = domain.Product.ProductID,
            PrecioUnitario = domain.UnitPrice,
            Cantidad = domain.Quantity,
            TotalDetalle = domain.TotalDetail
        };
    }

    /// <summary>
    /// Transforms a collection of domain details into infrastructure entities.
    /// </summary>
    public static List<DetalleVentaEntity> ToEntities(this IEnumerable<SaleDetail> details, int saleId)
    {
        return details.Select(d => d.ToEntity(saleId)).ToList();
    }
}
