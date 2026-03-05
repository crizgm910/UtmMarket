namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa el esquema de la tabla 'Venta' para persistencia.
/// Optimizado para Native AOT y mapeo manual de datos.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public int TotalArticulos
    {
        get => field;
        set => field = value <= 0 ? throw new ArgumentException("CHECK constraint: TotalArticulos > 0") : value;
    }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("CHECK constraint: TotalVenta >= 0") : value;
    }

    public byte Estatus
    {
        get => field;
        set => field = (value < 1 || value > 3) ? throw new ArgumentException("CHECK constraint: Estatus must be 1, 2, or 3") : value;
    }
}
