using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Lightweight option shown in the party picker on the payment form. Wraps a supplier or buyer
/// id together with a display name so the picker can bind to a friendly list while the view model
/// keeps the underlying id.
/// </summary>
public class GbPartyOption
{
    public GbPartyOption(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Guid Id { get; }

    public string Name { get; }

    public override string ToString() => Name;
}

/// <summary>
/// Backs the cash/bank-book payment add/edit form (Module 9). Presents a party-type picker
/// (Supplier = money out, Buyer = money in) and a party picker whose contents are filtered by the
/// selected type. When an <see cref="IdParameter"/> is supplied via navigation it loads the
/// existing payment; otherwise it starts a new one. Saving records a standalone money movement and
/// never mutates the linked purchase/sale <c>PaidAmount</c>.
/// </summary>
public class GbPaymentEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbpaymentedit";
    public const string IdParameter = "id";

    private readonly GbPaymentStore _paymentStore;
    private readonly GbSupplierStore _supplierStore;
    private readonly GbBuyerStore _buyerStore;

    private Guid? _id;
    private string _title = "New Payment";
    private DateTime _date = DateTime.Today;
    private PaymentPartyType _partyType = PaymentPartyType.Supplier;
    private GbPartyOption? _selectedParty;
    private decimal _amount;
    private PaymentMode _paymentMode = PaymentMode.Cash;
    private string? _referenceNumber;
    private string? _notes;
    private bool _isBusy;
    private bool _isLoadingParties;
    private string? _errorMessage;

    public GbPaymentEditViewModel(
        GbPaymentStore paymentStore,
        GbSupplierStore supplierStore,
        GbBuyerStore buyerStore)
    {
        _paymentStore = paymentStore;
        _supplierStore = supplierStore;
        _buyerStore = buyerStore;

        Parties = new ObservableCollection<GbPartyOption>();
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public IReadOnlyList<PaymentPartyType> PartyTypes { get; } = Enum.GetValues<PaymentPartyType>();

    public IReadOnlyList<PaymentMode> PaymentModes { get; } = Enum.GetValues<PaymentMode>();

    public ObservableCollection<GbPartyOption> Parties { get; }

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    public PaymentPartyType PartyType
    {
        get => _partyType;
        set
        {
            if (SetProperty(ref _partyType, value))
            {
                OnPropertyChanged(nameof(PartyLabel));
                OnPropertyChanged(nameof(DirectionHint));
                // Reload the party list for the new type; drop any stale selection.
                _ = ReloadPartiesAsync(preserveSelectionId: null);
            }
        }
    }

    public GbPartyOption? SelectedParty
    {
        get => _selectedParty;
        set => SetProperty(ref _selectedParty, value);
    }

    public decimal Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public PaymentMode PaymentMode
    {
        get => _paymentMode;
        set => SetProperty(ref _paymentMode, value);
    }

    public string? ReferenceNumber
    {
        get => _referenceNumber;
        set => SetProperty(ref _referenceNumber, value);
    }

    public string? Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    /// <summary>Picker label that reflects the currently selected party type.</summary>
    public string PartyLabel => PartyType == PaymentPartyType.Buyer ? "Buyer" : "Supplier";

    /// <summary>Short hint describing the cash direction implied by the party type.</summary>
    public string DirectionHint => PartyType == PaymentPartyType.Buyer
        ? "Money received from a buyer (cash in)."
        : "Money paid to a supplier (cash out).";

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

    public bool IsLoadingParties
    {
        get => _isLoadingParties;
        set => SetProperty(ref _isLoadingParties, value);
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
        if (query.TryGetValue(IdParameter, out var value) &&
            Guid.TryParse(Convert.ToString(value), out var id))
        {
            await LoadAsync(id);
        }
        else
        {
            // New entry: seed the party list for the default (supplier) type.
            await ReloadPartiesAsync(preserveSelectionId: null);
        }
    }

    private async Task LoadAsync(Guid id)
    {
        var payment = await _paymentStore.GetByIdAsync(id);
        if (payment is null)
        {
            return;
        }

        _id = payment.Id;
        Title = "Edit Payment";
        Date = payment.Date;
        Amount = payment.Amount;
        PaymentMode = payment.Mode;
        ReferenceNumber = payment.ReferenceNumber;
        Notes = payment.Notes;

        // Set the backing field directly so the setter's reload doesn't race the explicit one below.
        _partyType = payment.Party;
        OnPropertyChanged(nameof(PartyType));
        OnPropertyChanged(nameof(PartyLabel));
        OnPropertyChanged(nameof(DirectionHint));

        await ReloadPartiesAsync(preserveSelectionId: payment.PartyId);
    }

    /// <summary>
    /// Loads the party options for the current <see cref="PartyType"/> from the appropriate master
    /// store, then restores the selection matching <paramref name="preserveSelectionId"/> if given.
    /// </summary>
    private async Task ReloadPartiesAsync(Guid? preserveSelectionId)
    {
        try
        {
            IsLoadingParties = true;

            var options = new List<GbPartyOption>();
            if (PartyType == PaymentPartyType.Buyer)
            {
                var buyers = await _buyerStore.GetAllAsync();
                options.AddRange(buyers
                    .Where(b => b.IsActive || b.Id == preserveSelectionId)
                    .Select(b => new GbPartyOption(b.Id, b.CompanyName)));
            }
            else
            {
                var suppliers = await _supplierStore.GetAllAsync();
                options.AddRange(suppliers
                    .Where(s => s.IsActive || s.Id == preserveSelectionId)
                    .Select(s => new GbPartyOption(s.Id, s.Name)));
            }

            Parties.Clear();
            foreach (var option in options)
            {
                Parties.Add(option);
            }

            SelectedParty = preserveSelectionId is null
                ? null
                : Parties.FirstOrDefault(p => p.Id == preserveSelectionId.Value);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load parties: {ex.Message}";
        }
        finally
        {
            IsLoadingParties = false;
        }
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var payment = new GbPayment
        {
            Id = _id ?? Guid.Empty,
            Date = Date,
            Party = PartyType,
            PartyId = SelectedParty!.Id,
            PartyName = SelectedParty.Name,
            Amount = Amount,
            Mode = PaymentMode,
            ReferenceNumber = Trim(ReferenceNumber),
            Notes = Trim(Notes)
        };

        try
        {
            IsBusy = true;
            await _paymentStore.SaveAsync(payment);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save payment: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (SelectedParty is null)
        {
            return $"Select a {PartyLabel.ToLowerInvariant()}.";
        }

        if (Amount <= 0)
        {
            return "Amount must be greater than zero.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
