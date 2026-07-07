using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Profit &amp; Loss report (Reports module). Computes, for the selected period, the full operating
/// result of the grass broom business:
/// <code>
///   Net profit = Sales revenue
///              − Purchases (raw grass cost)
///              − Daily labour wages
///              − Packing labour wages
///              − Operating expenses
/// </code>
/// This is intentionally more complete than the dashboard's Monthly Profit tile (which shows only
/// Sales − Purchases − Expenses); the P&amp;L additionally subtracts labour and packing wages to give
/// the true bottom line. All figures come from the existing SQLite ledgers; nothing is written.
/// </summary>
public sealed class GbProfitLossViewModel : GbReportBaseViewModel
{
    public const string Route = "gb-report-profit-loss";

    private readonly GbSaleStore _saleStore;
    private readonly GbPurchaseStore _purchaseStore;
    private readonly GbWorkEntryStore _workEntryStore;
    private readonly GbPackingEntryStore _packingEntryStore;
    private readonly GbExpenseStore _expenseStore;

    public GbProfitLossViewModel(
        GbSaleStore saleStore,
        GbPurchaseStore purchaseStore,
        GbWorkEntryStore workEntryStore,
        GbPackingEntryStore packingEntryStore,
        GbExpenseStore expenseStore)
    {
        _saleStore = saleStore;
        _purchaseStore = purchaseStore;
        _workEntryStore = workEntryStore;
        _packingEntryStore = packingEntryStore;
        _expenseStore = expenseStore;
    }

    public override string Title => "Profit & Loss";

    protected override async Task<IReadOnlyList<GbReportLine>> BuildReportAsync(DateTime from, DateTime to)
    {
        var sales = await _saleStore.GetByDateRangeAsync(from, to);
        var purchases = await _purchaseStore.GetByDateRangeAsync(from, to);
        var workEntries = await _workEntryStore.GetByDateRangeAsync(from, to);
        var packingEntries = await _packingEntryStore.GetByDateRangeAsync(from, to);
        var expenses = await _expenseStore.GetByDateRangeAsync(from, to);

        var salesTotal = sales.Sum(s => s.TotalAmount);
        var purchasesTotal = purchases.Sum(p => p.TotalAmount);
        var labourTotal = workEntries.Sum(e => e.TotalEarned);
        var packingTotal = packingEntries.Sum(e => e.TotalEarned);
        var expensesTotal = expenses.Sum(e => e.Amount);

        var costsTotal = purchasesTotal + labourTotal + packingTotal + expensesTotal;
        var netProfit = salesTotal - costsTotal;

        return new List<GbReportLine>
        {
            new() { Label = "Sales revenue", Detail = $"{sales.Count} sale(s)", Amount = salesTotal, IsEmphasized = true },
            new() { Label = "Purchases", Detail = $"{purchases.Count} purchase(s)", Amount = purchasesTotal },
            new() { Label = "Daily labour wages", Detail = $"{workEntries.Count} entry(s)", Amount = labourTotal },
            new() { Label = "Packing labour wages", Detail = $"{packingEntries.Count} entry(s)", Amount = packingTotal },
            new() { Label = "Operating expenses", Detail = $"{expenses.Count} expense(s)", Amount = expensesTotal },
            new() { Label = "Total costs", Amount = costsTotal, IsEmphasized = true },
            new() { Label = netProfit >= 0 ? "Net profit" : "Net loss", Amount = netProfit, IsEmphasized = true }
        };
    }
}
