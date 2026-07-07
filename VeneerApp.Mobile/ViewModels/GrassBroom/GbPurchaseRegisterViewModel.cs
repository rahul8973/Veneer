using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Purchase Register report (Reports module). Lists every purchase in the selected period — one
/// row per purchase showing supplier, total, paid, and pending — followed by a totals line. Data
/// comes from the existing purchase ledger in SQLite; the report is read-only.
/// </summary>
public sealed class GbPurchaseRegisterViewModel : GbReportBaseViewModel
{
    public const string Route = "gb-report-purchase-register";

    private readonly GbPurchaseStore _purchaseStore;

    public GbPurchaseRegisterViewModel(GbPurchaseStore purchaseStore) => _purchaseStore = purchaseStore;

    public override string Title => "Purchase Register";

    public override string? SecondaryColumnLabel => "Paid";

    public override string? TertiaryColumnLabel => "Pending";

    protected override async Task<IReadOnlyList<GbReportLine>> BuildReportAsync(DateTime from, DateTime to)
    {
        var purchases = await _purchaseStore.GetByDateRangeAsync(from, to);

        var lines = new List<GbReportLine>(purchases.Count + 1);
        foreach (var p in purchases)
        {
            lines.Add(new GbReportLine
            {
                Label = p.PurchaseDate.ToString("dd MMM yyyy"),
                Detail = p.SupplierName,
                Amount = p.TotalAmount,
                SecondaryAmount = p.PaidAmount,
                TertiaryAmount = p.PendingAmount
            });
        }

        lines.Add(new GbReportLine
        {
            Label = "Total",
            Detail = $"{purchases.Count} purchase(s)",
            Amount = purchases.Sum(p => p.TotalAmount),
            SecondaryAmount = purchases.Sum(p => p.PaidAmount),
            TertiaryAmount = purchases.Sum(p => p.PendingAmount),
            IsEmphasized = true
        });

        return lines;
    }
}
