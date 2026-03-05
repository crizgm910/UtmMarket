namespace UtmMarket.Core.Entities;

/// <summary>
/// Domain Entity representing a Product in the catalog.
/// </summary>
public class Product(int productId, string name, string sku, string brand, decimal price, int stock)
{
    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; set; } = sku;
    public string Brand { get; set; } = brand;

    public decimal Price
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("Price cannot be negative.") : value;
    } = price;

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("Stock cannot be negative.") : value;
    } = stock;
}
