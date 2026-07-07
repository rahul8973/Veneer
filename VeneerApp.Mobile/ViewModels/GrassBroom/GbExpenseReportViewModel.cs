using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Expense Report (Reports module). Summarizes operating expenses for the selected period broken
/// down by category (largest first), followed by a grand-total line. Uses the existing expense
/// ledger's category rollup helper; the report is read-only.
/// </summary>
public sealed class GbExpenseReportViewModel : GbReportBaseViewModel
{
    public const string Route = "gb-report-expense";

    private readonly GbExpenseStore _expenseStore;

    public GbExpenseReportViewModel(GbExpenseStore expenseStore) => _expenseStore = expenseStore;

    public override string Title => "Expense Report";

    protected override async Task<IReadOnlyList<GbReportLine>> BuildReportAsync(DateTime from, DateTime to)
    {
        var byCategory = await _expenseStore.GetTotalsByCategoryAsync(from, to);

        var lines = new List<GbReportLine>(byCategory.Count + 1);
        foreach (var (category, total) in byCategory)
        {
            lines.Add(new GbReportLine
            {
                Label = CategoryText(category),
                Amount = total
            });
        }

        lines.Add(new GbReportLine
        {
            Label = "Total",
            Detail = $"{byCategory.Count} category(s)",
            Amount = byCategory.Sum(c => c.Total),
            IsEmphasized = true
        });

        return lines;
    }

    private static string CategoryText(ExpenseCategory category) => category switch
    {
        ExpenseCategory.Miscellaneous => "Miscellaneous",
        _ => category.ToString()
    };
}
