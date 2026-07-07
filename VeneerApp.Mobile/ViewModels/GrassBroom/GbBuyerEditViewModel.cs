using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the buyer add/edit form (Module 6). When an <see cref="IdParameter"/> is supplied
/// via navigation it loads the existing buyer; otherwise it starts a new one.
/// </summary>
public class GbBuyerEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbbuyeredit";
    public const string IdParameter = "id";

    private readonly GbBuyerStore _buyerStore;

    private Guid? _id;
    private string _title = "New Buyer";
    private string _companyName = string.Empty;
    private string? _contactPerson;
    private string? _gst;
    private string? _address;
    private string? _phone;
    private string? _email;
    private string? _notes;
    private bool _isActive = true;
    private bool _isBusy;
    private string? _errorMessage;

    public GbBuyerEditViewModel(GbBuyerStore buyerStore)
    {
        _buyerStore = buyerStore;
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

    public string CompanyName
    {
        get => _companyName;
        set => SetProperty(ref _companyName, value);
    }

    public string? ContactPerson
    {
        get => _contactPerson;
        set => SetProperty(ref _contactPerson, value);
    }

    public string? Gst
    {
        get => _gst;
        set => SetProperty(ref _gst, value);
    }

    public string? Address
    {
        get => _address;
        set => SetProperty(ref _address, value);
    }

    public string? Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string? Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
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
        var buyer = await _buyerStore.GetByIdAsync(id);
        if (buyer is null)
        {
            return;
        }

        _id = buyer.Id;
        Title = "Edit Buyer";
        CompanyName = buyer.CompanyName;
        ContactPerson = buyer.ContactPerson;
        Gst = buyer.Gst;
        Address = buyer.Address;
        Phone = buyer.Phone;
        Email = buyer.Email;
        Notes = buyer.Notes;
        IsActive = buyer.IsActive;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var buyer = new GbBuyer
        {
            Id = _id ?? Guid.Empty,
            CompanyName = CompanyName.Trim(),
            ContactPerson = Trim(ContactPerson),
            Gst = Trim(Gst),
            Address = Trim(Address),
            Phone = Trim(Phone),
            Email = Trim(Email),
            Notes = Trim(Notes),
            IsActive = IsActive
        };

        try
        {
            IsBusy = true;
            await _buyerStore.SaveAsync(buyer);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save buyer: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (string.IsNullOrWhiteSpace(CompanyName))
        {
            return "Company name is required.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
