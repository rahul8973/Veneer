using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Services;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the buy-order list page: loads orders, supports refresh and delete,
/// and navigates to the add/edit page.
/// </summary>
public class BuyOrdersViewModel : ObservableObject
{
    private readonly IBuyOrderApiClient _apiClient;
    private readonly ISpeechService _speechService;
    private bool _isRefreshing;
    private bool _isBusy;
    private string? _errorMessage;
    private string? _statusMessage;
    private string? _searchText;

    public BuyOrdersViewModel(IBuyOrderApiClient apiClient, ISpeechService speechService)
    {
        _apiClient = apiClient;
        _speechService = speechService;
        Orders = new ObservableCollection<BuyOrder>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<BuyOrder>(async order => await GoToEditAsync(order));
        DeleteCommand = new Command<BuyOrder>(async order => await DeleteAsync(order));
        VoiceAddCommand = new Command(async () => await VoiceAddAsync(), () => !IsBusy);
        VoiceSearchCommand = new Command(async () => await VoiceSearchAsync(), () => !IsBusy);
        SearchCommand = new Command(async () => await SearchAsync());
        ClearSearchCommand = new Command(async () => await ClearSearchAsync());
    }

    public ObservableCollection<BuyOrder> Orders { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand VoiceAddCommand { get; }

    public ICommand VoiceSearchCommand { get; }

    public ICommand SearchCommand { get; }

    public ICommand ClearSearchCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                (VoiceAddCommand as Command)?.ChangeCanExecute();
                (VoiceSearchCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public string? StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(HasStatus));
            }
        }
    }

    public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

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

            var orders = await _apiClient.GetAllAsync();
            PopulateOrders(orders);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load buy orders: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private void PopulateOrders(IEnumerable<BuyOrder> orders)
    {
        Orders.Clear();
        foreach (var order in orders.OrderByDescending(o => o.OrderDate))
        {
            Orders.Add(order);
        }
    }

    private async Task VoiceAddAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            StatusMessage = "Listening...";

            var speech = await _speechService.ListenAsync();
            if (!speech.IsSuccess)
            {
                StatusMessage = null;
                ErrorMessage = speech.ErrorMessage;
                return;
            }

            StatusMessage = $"Heard: \"{speech.Text}\". Saving...";
            var created = await _apiClient.CreateFromVoiceAsync(speech.Text!);

            if (created is not null)
            {
                Orders.Insert(0, created);
                StatusMessage = $"Added order for {created.SupplierName}.";
            }
            else
            {
                StatusMessage = null;
                ErrorMessage = "The voice command could not be turned into a buy order.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = null;
            ErrorMessage = $"Voice add failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task VoiceSearchAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            StatusMessage = "Listening...";

            var speech = await _speechService.ListenAsync();
            if (!speech.IsSuccess)
            {
                StatusMessage = null;
                ErrorMessage = speech.ErrorMessage;
                return;
            }

            SearchText = speech.Text;
            StatusMessage = $"Heard: \"{speech.Text}\". Searching...";

            var response = await _apiClient.QueryByVoiceAsync(speech.Text!);
            if (response is null)
            {
                StatusMessage = null;
                ErrorMessage = "The query could not be understood.";
                return;
            }

            PopulateOrders(response.Orders);
            StatusMessage = response.Summary;
        }
        catch (Exception ex)
        {
            StatusMessage = null;
            ErrorMessage = $"Voice search failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchAsync()
    {
        var supplier = SearchText?.Trim();
        if (string.IsNullOrEmpty(supplier))
        {
            await LoadAsync();
            return;
        }

        try
        {
            IsRefreshing = true;
            ErrorMessage = null;

            var orders = await _apiClient.GetBySupplierAsync(supplier);
            PopulateOrders(orders);
            StatusMessage = orders.Count == 0
                ? $"No orders found for \"{supplier}\"."
                : $"Showing {orders.Count} order(s) for \"{supplier}\".";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to search buy orders: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private async Task ClearSearchAsync()
    {
        SearchText = null;
        StatusMessage = null;
        await LoadAsync();
    }

    private static Task GoToEditAsync(BuyOrder? order)
    {
        var parameters = new Dictionary<string, object>();
        if (order is not null)
        {
            parameters[BuyOrderEditViewModel.OrderParameter] = order;
        }

        return Shell.Current.GoToAsync(BuyOrderEditViewModel.Route, parameters);
    }

    private async Task DeleteAsync(BuyOrder? order)
    {
        if (order is null)
        {
            return;
        }

        try
        {
            if (await _apiClient.DeleteAsync(order.Id))
            {
                Orders.Remove(order);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete buy order: {ex.Message}";
        }
    }
}
