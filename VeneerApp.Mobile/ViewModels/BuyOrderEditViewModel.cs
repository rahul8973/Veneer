using System.Windows.Input;
using VeneerApp.Mobile.Services;
using VeneerApp.Shared.Enums;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.ViewModels;

/// <summary>
/// Backs the add/edit form. Receives an existing <see cref="BuyOrder"/> via navigation
/// for edits; otherwise starts a new order.
/// </summary>
public class BuyOrderEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "buyorderedit";
    public const string OrderParameter = "Order";

    private readonly IBuyOrderApiClient _apiClient;

    private Guid? _id;
    private string _title = "New Buy Order";
    private string _supplierName = string.Empty;
    private LogQuality _quality = LogQuality.High;
    private decimal _quantity;
    private UnitOfMeasure _unit = UnitOfMeasure.CubicMeter;
    private decimal _unitPrice;
    private Currency _currency = Currency.NPR;
    private DateTime _orderDate = DateTime.Today;
    private string? _notes;
    private bool _isBusy;
    private string? _errorMessage;

    public BuyOrderEditViewModel(IBuyOrderApiClient apiClient)
    {
        _apiClient = apiClient;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public IReadOnlyList<LogQuality> Qualities { get; } = Enum.GetValues<LogQuality>();

    public IReadOnlyList<UnitOfMeasure> Units { get; } = Enum.GetValues<UnitOfMeasure>();

    public IReadOnlyList<Currency> Currencies { get; } = Enum.GetValues<Currency>();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string SupplierName
    {
        get => _supplierName;
        set => SetProperty(ref _supplierName, value);
    }

    public LogQuality Quality
    {
        get => _quality;
        set => SetProperty(ref _quality, value);
    }

    public decimal Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public UnitOfMeasure Unit
    {
        get => _unit;
        set => SetProperty(ref _unit, value);
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set => SetProperty(ref _unitPrice, value);
    }

    public Currency Currency
    {
        get => _currency;
        set => SetProperty(ref _currency, value);
    }

    public DateTime OrderDate
    {
        get => _orderDate;
        set => SetProperty(ref _orderDate, value);
    }

    public string? Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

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

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(OrderParameter, out var value) && value is BuyOrder order)
        {
            _id = order.Id;
            Title = "Edit Buy Order";
            SupplierName = order.SupplierName;
            Quality = order.Quality;
            Quantity = order.Quantity;
            Unit = order.Unit;
            UnitPrice = order.UnitPrice;
            Currency = order.Currency;
            OrderDate = order.OrderDate.ToDateTime(TimeOnly.MinValue);
            Notes = order.Notes;
        }
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var order = new BuyOrder
        {
            Id = _id ?? Guid.NewGuid(),
            SupplierName = SupplierName.Trim(),
            Quality = Quality,
            Quantity = Quantity,
            Unit = Unit,
            UnitPrice = UnitPrice,
            Currency = Currency,
            OrderDate = DateOnly.FromDateTime(OrderDate),
            Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim()
        };

        try
        {
            IsBusy = true;

            var success = _id is null
                ? await _apiClient.CreateAsync(order) is not null
                : await _apiClient.UpdateAsync(order);

            if (success)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                ErrorMessage = "The server rejected the buy order. Please review the values and try again.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save buy order: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (string.IsNullOrWhiteSpace(SupplierName))
        {
            return "Supplier name is required.";
        }

        if (Quantity <= 0)
        {
            return "Quantity must be greater than zero.";
        }

        if (UnitPrice < 0)
        {
            return "Unit price cannot be negative.";
        }

        return null;
    }
}
