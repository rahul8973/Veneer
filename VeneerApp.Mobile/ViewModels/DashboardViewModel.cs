using System.Windows.Input;
using VeneerApp.Mobile.Services;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the dashboard page: shows a high-level business summary aggregated from
/// buy and sell orders (counts and totals).
/// </summary>
public class DashboardViewModel : ObservableObject
{
    private readonly IBuyOrderApiClient _buyOrderApiClient;
    private readonly ISellOrderApiClient _sellOrderApiClient;
    private readonly ISyncService _syncService;
    private bool _isBusy;
    private string? _errorMessage;
    private int _buyOrderCount;
    private int _sellOrderCount;
    private decimal _totalSpend;
    private decimal _totalRevenue;

    public DashboardViewModel(
        IBuyOrderApiClient buyOrderApiClient,
        ISellOrderApiClient sellOrderApiClient,
        ISyncService syncService)
    {
        _buyOrderApiClient = buyOrderApiClient;
        _sellOrderApiClient = sellOrderApiClient;
        _syncService = syncService;
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public ICommand RefreshCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public int BuyOrderCount
    {
        get => _buyOrderCount;
        set => SetProperty(ref _buyOrderCount, value);
    }

    public int SellOrderCount
    {
        get => _sellOrderCount;
        set => SetProperty(ref _sellOrderCount, value);
    }

    public decimal TotalSpend
    {
        get => _totalSpend;
        set
        {
            if (SetProperty(ref _totalSpend, value))
            {
                OnPropertyChanged(nameof(NetMargin));
            }
        }
    }

    public decimal TotalRevenue
    {
        get => _totalRevenue;
        set
        {
            if (SetProperty(ref _totalRevenue, value))
            {
                OnPropertyChanged(nameof(NetMargin));
            }
        }
    }

    public decimal NetMargin => TotalRevenue - TotalSpend;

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
            IsBusy = true;
            ErrorMessage = null;

            // Pull the latest server state into the local cache before computing the summary.
            // The offline facades only kick off a background sync and return the current cache,
            // so without awaiting a sync here the dashboard would keep showing stale totals and
            // never reflect changes made online.
            if (_syncService.IsOnline)
            {
                try
                {
                    await _syncService.SyncAsync();
                }
                catch
                {
                    // Best-effort: fall back to cached data if the sync fails.
                }
            }

            var buyOrders = await _buyOrderApiClient.GetAllAsync();
            var sellOrders = await _sellOrderApiClient.GetAllAsync();

            BuyOrderCount = buyOrders.Count;
            SellOrderCount = sellOrders.Count;
            TotalSpend = buyOrders.Sum(o => o.TotalPrice);
            TotalRevenue = sellOrders.Sum(o => o.TotalPrice);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load dashboard: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
