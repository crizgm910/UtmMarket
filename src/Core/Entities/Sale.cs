namespace UtmMarket.Core.Entities;

/// <summary>
/// Domain Aggregate representing a Sale transaction.
/// </summary>
public class Sale(int saleId, string folio)
{
    public int SaleID { get; init; } = saleId;
    public string Folio { get; init; } = folio;
    public DateTime SaleDate { get; set; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    
    public List<SaleDetail> Details { get; } = [];

    /// <summary>
    /// Total number of items across all details.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Final total amount of the sale.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    public void AddDetail(Product product, int quantity)
    {
        Details.Add(new SaleDetail(product, quantity));
    }
}
