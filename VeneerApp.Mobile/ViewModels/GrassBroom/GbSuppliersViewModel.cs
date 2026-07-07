using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom supplier list (Module 1). Loads suppliers from local SQLite and
/// enriches each row with ledger totals (total purchased, pending payment, purchase count).
/// </summary>
public class GbSuppliersViewModel : ObservableObject
{
    private readonly GbSupplierStore _supplierStore;
    private readonly GbPurchaseStore _purchaseStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbSuppliersViewModel(GbSupplierStore supplierStore, GbPurchaseStore purchaseStore)
    {
        _supplierStore = supplierStore;
        _purchaseStore = purchaseStore;
        Suppliers = new ObservableCollection<GbSupplierListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbSupplierListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbSupplierListItem>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbSupplierListItem> Suppliers { get; }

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

            var suppliers = await _supplierStore.GetAllAsync();

            Suppliers.Clear();
            foreach (var supplier in suppliers)
            {
                var purchases = await _purchaseStore.GetBySupplierAsync(supplier.Id);
                var totalPurchased = purchases.Sum(p => p.TotalAmount);
                var pendingPayment = purchases.Sum(p => p.PendingAmount);
                Suppliers.Add(new GbSupplierListItem(supplier, totalPurchased, pendingPayment, purchases.Count));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load suppliers: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbSupplierEditViewModel.Route
            : $"{GbSupplierEditViewModel.Route}?{GbSupplierEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbSupplierListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete supplier",
            $"Delete '{item.Name}'? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _supplierStore.DeleteAsync(item.Id);
            Suppliers.Remove(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete supplier: {ex.Message}";
        }
    }
}
