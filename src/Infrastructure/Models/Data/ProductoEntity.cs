namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa el esquema de la tabla 'Producto' para persistencia.
/// Optimizado para Native AOT y mapeo manual de datos.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    public int ProductoID { get; init; } = productoId;
    public string SKU { get; init; } = sku;
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("CHECK constraint: Precio >= 0") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("CHECK constraint: Stock >= 0") : value;
    }
}
