using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom dashboard (Module 10) — the landing page after sign-in. Shows
/// summary stat cards computed from local SQLite and a grid of tiles that navigate to each
/// of the ten modules.
/// </summary>
public class GbDashboardViewModel : ObservableObject
{
    private readonly GbPurchaseStore _purchaseStore;
    private readonly GbSaleStore _saleStore;
    private readonly GbSupplierStore _supplierStore;
    private readonly GbBuyerStore _buyerStore;
    private readonly GbExpenseStore _expenseStore;

    private bool _isRefreshing;
    private decimal _todayPurchaseTotal;
    private decimal _todaySalesTotal;
    private decimal _pendingSupplierPayments;
    private decimal _pendingBuyerPayments;
    private decimal _monthlyExpenses;
    private decimal _monthlyProfit;
    private string? _errorMessage;

    public GbDashboardViewModel(
        GbPurchaseStore purchaseStore,
        GbSaleStore saleStore,
        GbSupplierStore supplierStore,
        GbBuyerStore buyerStore,
        GbExpenseStore expenseStore)
    {
        _purchaseStore = purchaseStore;
        _saleStore = saleStore;
        _supplierStore = supplierStore;
        _buyerStore = buyerStore;
        _expenseStore = expenseStore;

        Tiles = new ObservableCollection<GbDashboardTile>(BuildTiles());
        RefreshCommand = new Command(async () => await LoadAsync());
        OpenTileCommand = new Command<GbDashboardTile>(async tile => await OpenTileAsync(tile));
    }

    public ObservableCollection<GbDashboardTile> Tiles { get; }

    public ICommand RefreshCommand { get; }

    public ICommand OpenTileCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public decimal TodayPurchaseTotal
    {
        get => _todayPurchaseTotal;
        set => SetProperty(ref _todayPurchaseTotal, value);
    }

    public decimal TodaySalesTotal
    {
        get => _todaySalesTotal;
        set => SetProperty(ref _todaySalesTotal, value);
    }

    public decimal PendingSupplierPayments
    {
        get => _pendingSupplierPayments;
        set => SetProperty(ref _pendingSupplierPayments, value);
    }

    public decimal PendingBuyerPayments
    {
        get => _pendingBuyerPayments;
        set => SetProperty(ref _pendingBuyerPayments, value);
    }

    public decimal MonthlyExpenses
    {
        get => _monthlyExpenses;
        set => SetProperty(ref _monthlyExpenses, value);
    }

    public decimal MonthlyProfit
    {
        get => _monthlyProfit;
        set => SetProperty(ref _monthlyProfit, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public async Task LoadAsync()
    {
        try
        {
            IsRefreshing = true;
            ErrorMessage = null;

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var purchases = await _purchaseStore.GetAllAsync();
            var sales = await _saleStore.GetAllAsync();

            TodayPurchaseTotal = purchases
                .Where(p => p.PurchaseDate.Date == today)
                .Sum(p => p.TotalAmount);

            TodaySalesTotal = sales
                .Where(s => s.SaleDate.Date == today)
                .Sum(s => s.TotalAmount);

            PendingSupplierPayments = purchases.Sum(p => p.PendingAmount);
            PendingBuyerPayments = sales.Sum(s => s.OutstandingAmount);

            // Monthly profit: sales minus purchases minus operational expenses in the current month.
            var monthlySales = sales
                .Where(s => s.SaleDate.Date >= monthStart)
                .Sum(s => s.TotalAmount);
            var monthlyPurchases = purchases
                .Where(p => p.PurchaseDate.Date >= monthStart)
                .Sum(p => p.TotalAmount);
            MonthlyExpenses = await _expenseStore.GetTotalBetweenAsync(monthStart, today);
            MonthlyProfit = monthlySales - monthlyPurchases - MonthlyExpenses;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load dashboard: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task OpenTileAsync(GbDashboardTile? tile)
    {
        if (tile is null)
        {
            return;
        }

        await Shell.Current.GoToAsync(tile.Route);
    }

    /// <summary>Builds the ten module tiles in the order described by the specification.</summary>
    private static IEnumerable<GbDashboardTile> BuildTiles() =>
    [
        new("Suppliers", "🧑\u200D🌾", "//GbSuppliersPage", "#1565C0"),
        new("Purchases", "📦", "//GbPurchasesPage", "#2E7D32"),
        new("Daily Labour", "👷", "//GbWorkersPage", "#6A1B9A"),
        new("Packing Labour", "🧵", "//GbPackingWorkersPage", "#00838F"),
        new("Inventory", "🏬", "//GbInventoryPage", "#EF6C00"),
        new("Buyers", "🤝", "//GbBuyersPage", "#283593"),
        new("Sales", "🧾", "//GbSalesPage", "#AD1457"),
        new("Expenses", "💸", "//GbExpensesPage", "#C62828"),
        new("Payments", "💰", "//GbPaymentsPage", "#00695C"),
        new("Reports", "📊", "//GbReportsPage", "#4527A0"),
    ];
}
