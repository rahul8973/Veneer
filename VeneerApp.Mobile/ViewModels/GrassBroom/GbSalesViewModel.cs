using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom sales list (Module 7). Loads sales from local SQLite, newest first,
/// and supports add/edit/delete.
/// </summary>
public class GbSalesViewModel : ObservableObject
{
    private readonly GbSaleStore _saleStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbSalesViewModel(GbSaleStore saleStore)
    {
        _saleStore = saleStore;
        Sales = new ObservableCollection<GbSaleListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbSaleListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbSaleListItem>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbSaleListItem> Sales { get; }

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

            var sales = await _saleStore.GetAllAsync();

            Sales.Clear();
            foreach (var sale in sales)
            {
                Sales.Add(new GbSaleListItem(sale));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load sales: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbSaleEditViewModel.Route
            : $"{GbSaleEditViewModel.Route}?{GbSaleEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbSaleListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete sale",
            $"Delete the sale to '{item.BuyerName}' on {item.SaleDate:yyyy-MM-dd}?",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _saleStore.DeleteAsync(item.Id);
            Sales.Remove(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete sale: {ex.Message}";
        }
    }
}

/// <summary>List-row wrapper exposing display-friendly fields for a sale.</summary>
public class GbSaleListItem
{
    public GbSaleListItem(GbSale sale) => Sale = sale;

    public GbSale Sale { get; }

    public Guid Id => Sale.Id;

    public string BuyerName => Sale.BuyerName;

    public string? InvoiceNumber => Sale.InvoiceNumber;

    public DateTime SaleDate => Sale.SaleDate;

    public decimal NetWeight => Sale.NetWeight;

    public decimal TotalAmount => Sale.TotalAmount;

    public decimal OutstandingAmount => Sale.OutstandingAmount;

    public string PaymentStatusText => ((PaymentStatus)Sale.PaymentStatus).ToString();
}
