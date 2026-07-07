using System.Collections.ObjectModel;
using System.Windows.Input;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the Grass Broom reports hub (Reports module) — the landing page for the Reports flyout
/// entry. Presents a tile per financial report and navigates to each report's detail page. The hub
/// itself holds no data; all figures are computed on the report pages from the SQLite ledgers.
/// </summary>
public sealed class GbReportsViewModel : ObservableObject
{
    public GbReportsViewModel()
    {
        Tiles = new ObservableCollection<GbReportTile>(BuildTiles());
        OpenTileCommand = new Command<GbReportTile>(async tile => await OpenTileAsync(tile));
    }

    public ObservableCollection<GbReportTile> Tiles { get; }

    public ICommand OpenTileCommand { get; }

    private static async Task OpenTileAsync(GbReportTile? tile)
    {
        if (tile is null)
        {
            return;
        }

        await Shell.Current.GoToAsync(tile.Route);
    }

    private static IEnumerable<GbReportTile> BuildTiles() =>
    [
        new("Profit & Loss", "📈", "Sales less purchases, wages and expenses",
            GbProfitLossViewModel.Route, "#2E7D32"),
        new("Purchase Register", "📦", "Every purchase with paid and pending",
            GbPurchaseRegisterViewModel.Route, "#1565C0"),
        new("Sales Register", "🧾", "Every sale with received and outstanding",
            GbSalesRegisterViewModel.Route, "#AD1457"),
        new("Expense Report", "💸", "Operating expenses by category",
            GbExpenseReportViewModel.Route, "#C62828"),
    ];
}
