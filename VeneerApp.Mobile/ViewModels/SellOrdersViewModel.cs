using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Services;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the sell-order list page: loads orders, supports refresh, customer search,
/// and delete, and navigates to the add/edit page.
/// </summary>
public class SellOrdersViewModel : ObservableObject
{
    private readonly ISellOrderApiClient _apiClient;
    private bool _isRefreshing;
    private string? _errorMessage;
    private string? _searchText;

    public SellOrdersViewModel(ISellOrderApiClient apiClient)
    {
        _apiClient = apiClient;
        Orders = new ObservableCollection<SellOrder>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<SellOrder>(async order => await GoToEditAsync(order));
        DeleteCommand = new Command<SellOrder>(async order => await DeleteAsync(order));
        SearchCommand = new Command(async () => await SearchAsync());
        ClearSearchCommand = new Command(async () => await ClearSearchAsync());
    }

    public ObservableCollection<SellOrder> Orders { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand SearchCommand { get; }

    public ICommand ClearSearchCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public string? SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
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

            var orders = await _apiClient.GetAllAsync();
            PopulateOrders(orders);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load sell orders: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private void PopulateOrders(IEnumerable<SellOrder> orders)
    {
        Orders.Clear();
        foreach (var order in orders.OrderByDescending(o => o.OrderDate))
        {
            Orders.Add(order);
        }
    }

    private async Task SearchAsync()
    {
        var customer = SearchText?.Trim();
        if (string.IsNullOrEmpty(customer))
        {
            await LoadAsync();
            return;
        }

        try
        {
            IsRefreshing = true;
            ErrorMessage = null;

            var orders = await _apiClient.GetByCustomerAsync(customer);
            PopulateOrders(orders);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to search sell orders: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private async Task ClearSearchAsync()
    {
        SearchText = null;
        await LoadAsync();
    }

    private static Task GoToEditAsync(SellOrder? order)
    {
        var parameters = new Dictionary<string, object>();
        if (order is not null)
        {
            parameters[SellOrderEditViewModel.OrderParameter] = order;
        }

        return Shell.Current.GoToAsync(SellOrderEditViewModel.Route, parameters);
    }

    private async Task DeleteAsync(SellOrder? order)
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
            ErrorMessage = $"Unable to delete sell order: {ex.Message}";
        }
    }
}
