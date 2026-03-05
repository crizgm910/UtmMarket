namespace UtmMarket.Core.Entities;

/// <summary>
/// Represents the current state of a sale transaction.
/// </summary>
public enum SaleStatus
{
    Pending,
    Completed,
    Cancelled,
    Refunded
}
