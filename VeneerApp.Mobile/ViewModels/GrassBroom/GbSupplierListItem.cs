using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// List-row wrapper for a supplier that carries the computed ledger summary fields
/// (total purchased and pending payment) shown on the supplier list.
/// </summary>
public class GbSupplierListItem
{
    public GbSupplierListItem(GbSupplier supplier, decimal totalPurchased, decimal pendingPayment, int purchaseCount)
    {
        Supplier = supplier;
        TotalPurchased = totalPurchased;
        PendingPayment = pendingPayment;
        PurchaseCount = purchaseCount;
    }

    public GbSupplier Supplier { get; }

    public Guid Id => Supplier.Id;

    public string Name => Supplier.Name;

    public string? Mobile => Supplier.Mobile;

    public bool IsActive => Supplier.IsActive;

    public string StatusText => Supplier.IsActive ? "Active" : "Inactive";

    /// <summary>Total value of all purchases from this supplier.</summary>
    public decimal TotalPurchased { get; }

    /// <summary>Outstanding amount still owed to this supplier.</summary>
    public decimal PendingPayment { get; }

    /// <summary>Number of purchases recorded for this supplier (purchase history count).</summary>
    public int PurchaseCount { get; }
}
