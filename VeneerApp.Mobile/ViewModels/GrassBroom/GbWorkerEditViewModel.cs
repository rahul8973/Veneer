using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the worker add/edit form (Module 3). Captures the worker master including the fixed
/// daily wage and the per-bundle contract rate. When an <see cref="IdParameter"/> is supplied
/// via navigation it loads the existing worker; otherwise it starts a new one.
/// </summary>
public class GbWorkerEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbworkeredit";
    public const string IdParameter = "id";

    private readonly GbWorkerStore _workerStore;

    private Guid? _id;
    private string _title = "New Worker";
    private string _name = string.Empty;
    private string? _mobile;
    private string? _address;
    private decimal _dailyWage;
    private decimal _bundleRate;
    private string? _notes;
    private bool _isActive = true;
    private bool _isBusy;
    private string? _errorMessage;

    public GbWorkerEditViewModel(GbWorkerStore workerStore)
    {
        _workerStore = workerStore;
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

    public decimal DailyWage
    {
        get => _dailyWage;
        set => SetProperty(ref _dailyWage, value);
    }

    public decimal BundleRate
    {
        get => _bundleRate;
        set => SetProperty(ref _bundleRate, value);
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
        var worker = await _workerStore.GetByIdAsync(id);
        if (worker is null)
        {
            return;
        }

        _id = worker.Id;
        Title = "Edit Worker";
        Name = worker.Name;
        Mobile = worker.Mobile;
        Address = worker.Address;
        DailyWage = worker.DailyWage;
        BundleRate = worker.BundleRate;
        Notes = worker.Notes;
        IsActive = worker.IsActive;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var worker = new GbWorker
        {
            Id = _id ?? Guid.Empty,
            Name = Name.Trim(),
            Mobile = Trim(Mobile),
            Address = Trim(Address),
            DailyWage = DailyWage,
            BundleRate = BundleRate,
            Notes = Trim(Notes),
            IsActive = IsActive
        };

        try
        {
            IsBusy = true;
            await _workerStore.SaveAsync(worker);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save worker: {ex.Message}";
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
            return "Worker name is required.";
        }

        if (DailyWage < 0)
        {
            return "Daily wage cannot be negative.";
        }

        if (BundleRate < 0)
        {
            return "Bundle rate cannot be negative.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
