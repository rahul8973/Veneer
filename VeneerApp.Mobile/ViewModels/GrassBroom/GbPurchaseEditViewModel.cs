using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the purchase add/edit form (Module 2). Presents a supplier picker and a status
/// picker, and recomputes Final Weight (Net × 0.98) and Total (FinalWeight × Rate + Misc)
/// live as the user types.
/// </summary>
public class GbPurchaseEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbpurchaseedit";
    public const string IdParameter = "id";

    private readonly GbPurchaseStore _purchaseStore;
    private readonly GbSupplierStore _supplierStore;

    private Guid? _id;
    private string _title = "New Purchase";
    private GbSupplier? _selectedSupplier;
    private DateTime _purchaseDate = DateTime.Today;
    private string? _vehicleNumber;
    private string? _driverName;
    private decimal _grossWeight;
    private decimal _netWeight;
    private decimal _pricePerKg;
    private decimal _miscCharges;
    private decimal _paidAmount;
    private PurchaseStatus _status = PurchaseStatus.Received;
    private string? _remarks;
    private bool _isBusy;
    private string? _errorMessage;

    public GbPurchaseEditViewModel(GbPurchaseStore purchaseStore, GbSupplierStore supplierStore)
    {
        _purchaseStore = purchaseStore;
        _supplierStore = supplierStore;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ObservableRangeList<GbSupplier> Suppliers { get; } = new();

    public IReadOnlyList<PurchaseStatus> Statuses { get; } = Enum.GetValues<PurchaseStatus>();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public GbSupplier? SelectedSupplier
    {
        get => _selectedSupplier;
        set => SetProperty(ref _selectedSupplier, value);
    }

    public DateTime PurchaseDate
    {
        get => _purchaseDate;
        set => SetProperty(ref _purchaseDate, value);
    }

    public string? VehicleNumber
    {
        get => _vehicleNumber;
        set => SetProperty(ref _vehicleNumber, value);
    }

    public string? DriverName
    {
        get => _driverName;
        set => SetProperty(ref _driverName, value);
    }

    public decimal GrossWeight
    {
        get => _grossWeight;
        set => SetProperty(ref _grossWeight, value);
    }

    public decimal NetWeight
    {
        get => _netWeight;
        set
        {
            if (SetProperty(ref _netWeight, value))
            {
                OnPropertyChanged(nameof(FinalWeight));
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(PendingAmount));
            }
        }
    }

    public decimal PricePerKg
    {
        get => _pricePerKg;
        set
        {
            if (SetProperty(ref _pricePerKg, value))
            {
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(PendingAmount));
            }
        }
    }

    public decimal MiscCharges
    {
        get => _miscCharges;
        set
        {
            if (SetProperty(ref _miscCharges, value))
            {
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(PendingAmount));
            }
        }
    }

    public decimal PaidAmount
    {
        get => _paidAmount;
        set
        {
            if (SetProperty(ref _paidAmount, value))
            {
                OnPropertyChanged(nameof(PendingAmount));
            }
        }
    }

    public PurchaseStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string? Remarks
    {
        get => _remarks;
        set => SetProperty(ref _remarks, value);
    }

    /// <summary>Live final weight: Net × 0.98.</summary>
    public decimal FinalWeight => GbPurchase.ComputeFinalWeight(NetWeight);

    /// <summary>Live total: FinalWeight × PricePerKg + MiscCharges.</summary>
    public decimal TotalAmount => GbPurchase.ComputeTotal(FinalWeight, PricePerKg, MiscCharges);

    /// <summary>Live outstanding balance: Total − Paid.</summary>
    public decimal PendingAmount => Math.Max(0, TotalAmount - PaidAmount);

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                ((Command)SaveCommand).ChangeCanExecute();
            }
        }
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

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        await LoadSuppliersAsync();

        if (query.TryGetValue(IdParameter, out var value) &&
            Guid.TryParse(Convert.ToString(value), out var id))
        {
            await LoadAsync(id);
        }
    }

    private async Task LoadSuppliersAsync()
    {
        var suppliers = await _supplierStore.GetAllAsync();
        Suppliers.ReplaceAll(suppliers.Where(s => s.IsActive || s.Id == SelectedSupplier?.Id));
    }

    private async Task LoadAsync(Guid id)
    {
        var purchase = await _purchaseStore.GetByIdAsync(id);
        if (purchase is null)
        {
            return;
        }

        _id = purchase.Id;
        Title = "Edit Purchase";
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == purchase.SupplierId)
                           ?? await _supplierStore.GetByIdAsync(purchase.SupplierId);
        PurchaseDate = purchase.PurchaseDate;
        VehicleNumber = purchase.VehicleNumber;
        DriverName = purchase.DriverName;
        GrossWeight = purchase.GrossWeight;
        NetWeight = purchase.NetWeight;
        PricePerKg = purchase.PricePerKg;
        MiscCharges = purchase.MiscCharges;
        PaidAmount = purchase.PaidAmount;
        Status = (PurchaseStatus)purchase.Status;
        Remarks = purchase.Remarks;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var purchase = new GbPurchase
        {
            Id = _id ?? Guid.Empty,
            SupplierId = SelectedSupplier!.Id,
            SupplierName = SelectedSupplier.Name,
            PurchaseDate = PurchaseDate,
            VehicleNumber = Trim(VehicleNumber),
            DriverName = Trim(DriverName),
            GrossWeight = GrossWeight,
            NetWeight = NetWeight,
            PricePerKg = PricePerKg,
            MiscCharges = MiscCharges,
            PaidAmount = PaidAmount,
            Status = (int)Status,
            Remarks = Trim(Remarks)
            // FinalWeight and TotalAmount are recomputed by the store on save.
        };

        try
        {
            IsBusy = true;
            await _purchaseStore.SaveAsync(purchase);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save purchase: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (SelectedSupplier is null)
        {
            return "Please select a supplier.";
        }

        if (NetWeight <= 0)
        {
            return "Net weight must be greater than zero.";
        }

        if (PricePerKg <= 0)
        {
            return "Price per kg must be greater than zero.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
