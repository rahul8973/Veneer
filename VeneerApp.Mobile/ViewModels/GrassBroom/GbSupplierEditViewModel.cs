using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the supplier add/edit form (Module 1). When an <see cref="IdParameter"/> is supplied
/// via navigation it loads the existing supplier; otherwise it starts a new one.
/// </summary>
public class GbSupplierEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbsupplieredit";
    public const string IdParameter = "id";

    private readonly GbSupplierStore _supplierStore;

    private Guid? _id;
    private string _title = "New Supplier";
    private string _name = string.Empty;
    private string? _mobile;
    private string? _address;
    private string? _gst;
    private string? _state;
    private string? _bankDetails;
    private string? _notes;
    private bool _isActive = true;
    private bool _isBusy;
    private string? _errorMessage;

    public GbSupplierEditViewModel(GbSupplierStore supplierStore)
    {
        _supplierStore = supplierStore;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string? Mobile
    {
        get => _mobile;
        set => SetProperty(ref _mobile, value);
    }

    public string? Address
    {
        get => _address;
        set => SetProperty(ref _address, value);
    }

    public string? Gst
    {
        get => _gst;
        set => SetProperty(ref _gst, value);
    }

    public string? State
    {
        get => _state;
        set => SetProperty(ref _state, value);
    }

    public string? BankDetails
    {
        get => _bankDetails;
        set => SetProperty(ref _bankDetails, value);
    }

    public string? Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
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

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(IdParameter, out var value) &&
            Guid.TryParse(Convert.ToString(value), out var id))
        {
            await LoadAsync(id);
        }
    }

    private async Task LoadAsync(Guid id)
    {
        var supplier = await _supplierStore.GetByIdAsync(id);
        if (supplier is null)
        {
            return;
        }

        _id = supplier.Id;
        Title = "Edit Supplier";
        Name = supplier.Name;
        Mobile = supplier.Mobile;
        Address = supplier.Address;
        Gst = supplier.Gst;
        State = supplier.State;
        BankDetails = supplier.BankDetails;
        Notes = supplier.Notes;
        IsActive = supplier.IsActive;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var supplier = new GbSupplier
        {
            Id = _id ?? Guid.Empty,
            Name = Name.Trim(),
            Mobile = Trim(Mobile),
            Address = Trim(Address),
            Gst = Trim(Gst),
            State = Trim(State),
            BankDetails = Trim(BankDetails),
            Notes = Trim(Notes),
            IsActive = IsActive
        };

        try
        {
            IsBusy = true;
            await _supplierStore.SaveAsync(supplier);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save supplier: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            return "Supplier name is required.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
