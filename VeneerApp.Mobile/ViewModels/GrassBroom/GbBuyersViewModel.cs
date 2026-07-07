using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom buyer list (Module 6). Loads buyers from local SQLite and enriches
/// each row with ledger totals (total sold, outstanding, sale count).
/// </summary>
public class GbBuyersViewModel : ObservableObject
{
    private readonly GbBuyerStore _buyerStore;
    private readonly GbSaleStore _saleStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbBuyersViewModel(GbBuyerStore buyerStore, GbSaleStore saleStore)
    {
        _buyerStore = buyerStore;
        _saleStore = saleStore;
        Buyers = new ObservableCollection<GbBuyerListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbBuyerListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbBuyerListItem>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbBuyerListItem> Buyers { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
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

            var buyers = await _buyerStore.GetAllAsync();

            Buyers.Clear();
            foreach (var buyer in buyers)
            {
                var sales = await _saleStore.GetByBuyerAsync(buyer.Id);
                var totalSold = sales.Sum(s => s.TotalAmount);
                var outstanding = sales.Sum(s => s.OutstandingAmount);
                Buyers.Add(new GbBuyerListItem(buyer, totalSold, outstanding, sales.Count));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load buyers: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbBuyerEditViewModel.Route
            : $"{GbBuyerEditViewModel.Route}?{GbBuyerEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbBuyerListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete buyer",
            $"Delete '{item.CompanyName}'? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _buyerStore.DeleteAsync(item.Id);
            Buyers.Remove(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete buyer: {ex.Message}";
        }
    }
}
