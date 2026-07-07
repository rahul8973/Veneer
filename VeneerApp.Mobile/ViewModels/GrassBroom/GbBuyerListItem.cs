using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// List-row wrapper for a buyer that carries the computed ledger summary fields
/// (total sold and outstanding) shown on the buyer list.
/// </summary>
public class GbBuyerListItem
{
    public GbBuyerListItem(GbBuyer buyer, decimal totalSold, decimal outstanding, int saleCount)
    {
        Buyer = buyer;
        TotalSold = totalSold;
        Outstanding = outstanding;
        SaleCount = saleCount;
    }

    public GbBuyer Buyer { get; }

    public Guid Id => Buyer.Id;

    public string CompanyName => Buyer.CompanyName;

    public string? ContactPerson => Buyer.ContactPerson;

    public string? Phone => Buyer.Phone;

    public bool IsActive => Buyer.IsActive;

    public string StatusText => Buyer.IsActive ? "Active" : "Inactive";

    /// <summary>Total value of all sales to this buyer.</summary>
    public decimal TotalSold { get; }

    /// <summary>Outstanding amount still due from this buyer.</summary>
    public decimal Outstanding { get; }

    /// <summary>Number of sales recorded for this buyer (sales history count).</summary>
    public int SaleCount { get; }
}
