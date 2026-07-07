using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the sales add/edit form (Module 7). Presents a buyer picker and a payment-status
/// picker, and recomputes the Total (NetWeight × Rate + Misc) live as the user types.
/// </summary>
public class GbSaleEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbsaleedit";
    public const string IdParameter = "id";

    private readonly GbSaleStore _saleStore;
    private readonly GbBuyerStore _buyerStore;

    private Guid? _id;
    private string _title = "New Sale";
    private GbBuyer? _selectedBuyer;
    private string? _invoiceNumber;
    private DateTime _saleDate = DateTime.Today;
    private string? _vehicleNumber;
    private decimal _grossWeight;
    private decimal _netWeight;
    private decimal _pricePerKg;
    private decimal _miscCharges;
    private decimal _paidAmount;
    private PaymentStatus _paymentStatus = PaymentStatus.Pending;
    private string? _remarks;
    private bool _isBusy;
    private string? _errorMessage;

    public GbSaleEditViewModel(GbSaleStore saleStore, GbBuyerStore buyerStore)
    {
        _saleStore = saleStore;
        _buyerStore = buyerStore;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ObservableRangeList<GbBuyer> Buyers { get; } = new();

    public IReadOnlyList<PaymentStatus> PaymentStatuses { get; } = Enum.GetValues<PaymentStatus>();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public GbBuyer? SelectedBuyer
    {
        get => _selectedBuyer;
        set => SetProperty(ref _selectedBuyer, value);
    }

    public string? InvoiceNumber
    {
        get => _invoiceNumber;
        set => SetProperty(ref _invoiceNumber, value);
    }

    public DateTime SaleDate
    {
        get => _saleDate;
        set => SetProperty(ref _saleDate, value);
    }

    public string? VehicleNumber
    {
        get => _vehicleNumber;
        set => SetProperty(ref _vehicleNumber, value);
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
                OnPropertyChanged(nameof(TotalAmount));
                OnPropertyChanged(nameof(OutstandingAmount));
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
                OnPropertyChanged(nameof(OutstandingAmount));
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
                OnPropertyChanged(nameof(OutstandingAmount));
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
                OnPropertyChanged(nameof(OutstandingAmount));
            }
        }
    }

    public PaymentStatus PaymentStatus
    {
        get => _paymentStatus;
        set => SetProperty(ref _paymentStatus, value);
    }

    public string? Remarks
    {
        get => _remarks;
        set => SetProperty(ref _remarks, value);
    }

    /// <summary>Live total: NetWeight × PricePerKg + MiscCharges.</summary>
    public decimal TotalAmount => GbSale.ComputeTotal(NetWeight, PricePerKg, MiscCharges);

    /// <summary>Live outstanding balance: Total − Paid.</summary>
    public decimal OutstandingAmount => Math.Max(0, TotalAmount - PaidAmount);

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
        await LoadBuyersAsync();

        if (query.TryGetValue(IdParameter, out var value) &&
            Guid.TryParse(Convert.ToString(value), out var id))
        {
            await LoadAsync(id);
        }
    }

    private async Task LoadBuyersAsync()
    {
        var buyers = await _buyerStore.GetAllAsync();
        Buyers.ReplaceAll(buyers.Where(b => b.IsActive || b.Id == SelectedBuyer?.Id));
    }

    private async Task LoadAsync(Guid id)
    {
        var sale = await _saleStore.GetByIdAsync(id);
        if (sale is null)
        {
            return;
        }

        _id = sale.Id;
        Title = "Edit Sale";
        SelectedBuyer = Buyers.FirstOrDefault(b => b.Id == sale.BuyerId)
                        ?? await _buyerStore.GetByIdAsync(sale.BuyerId);
        InvoiceNumber = sale.InvoiceNumber;
        SaleDate = sale.SaleDate;
        VehicleNumber = sale.VehicleNumber;
        GrossWeight = sale.GrossWeight;
        NetWeight = sale.NetWeight;
        PricePerKg = sale.PricePerKg;
        MiscCharges = sale.MiscCharges;
        PaidAmount = sale.PaidAmount;
        PaymentStatus = (PaymentStatus)sale.PaymentStatus;
        Remarks = sale.Remarks;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var sale = new GbSale
        {
            Id = _id ?? Guid.Empty,
            BuyerId = SelectedBuyer!.Id,
            BuyerName = SelectedBuyer.CompanyName,
            InvoiceNumber = Trim(InvoiceNumber),
            SaleDate = SaleDate,
            VehicleNumber = Trim(VehicleNumber),
            GrossWeight = GrossWeight,
            NetWeight = NetWeight,
            PricePerKg = PricePerKg,
            MiscCharges = MiscCharges,
            PaidAmount = PaidAmount,
            PaymentStatus = (int)PaymentStatus,
            Remarks = Trim(Remarks)
            // TotalAmount is recomputed by the store on save.
        };

        try
        {
            IsBusy = true;
            await _saleStore.SaveAsync(sale);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save sale: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (SelectedBuyer is null)
        {
            return "Please select a buyer.";
        }

        if (NetWeight <= 0)
        {
            return "Net weight must be greater than zero.";
        }

        if (PricePerKg <= 0)
        {
            return "Rate per kg must be greater than zero.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
