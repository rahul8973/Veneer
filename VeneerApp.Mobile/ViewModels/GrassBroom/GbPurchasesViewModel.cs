using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom purchase list (Module 2). Loads purchases from local SQLite,
/// newest first, and supports add/edit/delete.
/// </summary>
public class GbPurchasesViewModel : ObservableObject
{
    private readonly GbPurchaseStore _purchaseStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbPurchasesViewModel(GbPurchaseStore purchaseStore)
    {
        _purchaseStore = purchaseStore;
        Purchases = new ObservableCollection<GbPurchaseListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbPurchaseListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbPurchaseListItem>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbPurchaseListItem> Purchases { get; }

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

            var purchases = await _purchaseStore.GetAllAsync();

            Purchases.Clear();
            foreach (var purchase in purchases)
            {
                Purchases.Add(new GbPurchaseListItem(purchase));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load purchases: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbPurchaseEditViewModel.Route
            : $"{GbPurchaseEditViewModel.Route}?{GbPurchaseEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbPurchaseListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete purchase",
            $"Delete the purchase from '{item.SupplierName}' on {item.PurchaseDate:yyyy-MM-dd}?",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _purchaseStore.DeleteAsync(item.Id);
            Purchases.Remove(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete purchase: {ex.Message}";
        }
    }
}

/// <summary>List-row wrapper exposing display-friendly fields for a purchase.</summary>
public class GbPurchaseListItem
{
    public GbPurchaseListItem(GbPurchase purchase) => Purchase = purchase;

    public GbPurchase Purchase { get; }

    public Guid Id => Purchase.Id;

    public string SupplierName => Purchase.SupplierName;

    public DateTime PurchaseDate => Purchase.PurchaseDate;

    public decimal NetWeight => Purchase.NetWeight;

    public decimal FinalWeight => Purchase.FinalWeight;

    public decimal TotalAmount => Purchase.TotalAmount;

    public decimal PendingAmount => Purchase.PendingAmount;

    public string StatusText => ((PurchaseStatus)Purchase.Status).ToString();
}
