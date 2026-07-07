using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Sales Register report (Reports module). Lists every sale in the selected period — one row per
/// sale showing buyer, total, received, and outstanding — followed by a totals line. Data comes
/// from the existing sales ledger in SQLite; the report is read-only.
/// </summary>
public sealed class GbSalesRegisterViewModel : GbReportBaseViewModel
{
    public const string Route = "gb-report-sales-register";

    private readonly GbSaleStore _saleStore;

    public GbSalesRegisterViewModel(GbSaleStore saleStore) => _saleStore = saleStore;

    public override string Title => "Sales Register";

    public override string? SecondaryColumnLabel => "Received";

    public override string? TertiaryColumnLabel => "Outstanding";

    protected override async Task<IReadOnlyList<GbReportLine>> BuildReportAsync(DateTime from, DateTime to)
    {
        var sales = await _saleStore.GetByDateRangeAsync(from, to);

        var lines = new List<GbReportLine>(sales.Count + 1);
        foreach (var s in sales)
        {
            lines.Add(new GbReportLine
            {
                Label = s.SaleDate.ToString("dd MMM yyyy"),
                Detail = s.BuyerName,
                Amount = s.TotalAmount,
                SecondaryAmount = s.PaidAmount,
                TertiaryAmount = s.OutstandingAmount
            });
        }

        lines.Add(new GbReportLine
        {
            Label = "Total",
            Detail = $"{sales.Count} sale(s)",
            Amount = sales.Sum(s => s.TotalAmount),
            SecondaryAmount = sales.Sum(s => s.PaidAmount),
            TertiaryAmount = sales.Sum(s => s.OutstandingAmount),
            IsEmphasized = true
        });

        return lines;
    }
}
