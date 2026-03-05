namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa el esquema de la tabla 'DetalleVenta' para persistencia.
/// Optimizado para Native AOT y mapeo manual de datos.
/// </summary>
public partial class DetalleVentaEntity(int detalleId)
{
    public int DetalleID { get; init; } = detalleId;
    public int VentaID { get; set; }
    public int ProductoID { get; set; }

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("CHECK constraint: PrecioUnitario >= 0") : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value <= 0 ? throw new ArgumentException("CHECK constraint: Cantidad > 0") : value;
    }

    public decimal TotalDetalle { get; set; }
}
