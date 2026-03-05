namespace UtmMarket.Core.Entities;

/// <summary>
/// Domain Entity representing a line item in a sale.
/// Captures historical pricing to protect against future product price changes.
/// </summary>
public class SaleDetail(Product product, int quantity)
{
    public Product Product { get; init; } = product ?? throw new ArgumentNullException(nameof(product));
    
    public int Quantity 
    { 
        get => field; 
        set => field = value <= 0 ? throw new ArgumentException("Quantity must be greater than zero.") : value; 
    } = quantity;

    /// <summary>
    /// Captured price at the moment of sale.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Calculated total for this specific line item.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
