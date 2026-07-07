using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom inventory ledger (Module 5). Shows every packed-bundle stock movement
/// together with the running on-hand balance (in bundles and derived kilograms), and lets the user
/// record a new movement in or out. Inventory is a fully manual ledger: a Stock In movement adds
/// bundles (packing output, returns, opening stock) and a Stock Out movement removes them (sales
/// dispatch, wastage, physical-count correction). The on-hand balance is the running sum of In
/// minus Out.
/// </summary>
public class GbInventoryViewModel : ObservableObject
{
    private readonly GbInventoryStore _inventoryStore;

    private int _onHandBundles;
    private DateTime _entryDate = DateTime.Today;
    private StockMovementType _entryType = StockMovementType.In;
    private int _entryBundles;
    private string? _entryNotes;
    private bool _isBusy;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbInventoryViewModel(GbInventoryStore inventoryStore)
    {
        _inventoryStore = inventoryStore;
        Movements = new ObservableCollection<GbInventoryMovement>();
        AddCommand = new Command(async () => await AddAsync(), () => !IsBusy);
        DeleteCommand = new Command<GbInventoryMovement>(async movement => await DeleteAsync(movement));
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<GbInventoryMovement> Movements { get; }

    public IReadOnlyList<StockMovementType> MovementTypes { get; } = Enum.GetValues<StockMovementType>();

    public ICommand AddCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand RefreshCommand { get; }

    /// <summary>Bundles currently on hand (running sum of In minus Out, never negative).</summary>
    public int OnHandBundles
    {
        get => _onHandBundles;
        set
        {
            if (SetProperty(ref _onHandBundles, value))
            {
                OnPropertyChanged(nameof(OnHandWeightKg));
            }
        }
    }

    /// <summary>Weight of the on-hand bundles, in kilograms (bundles × 50 Kg).</summary>
    public decimal OnHandWeightKg => OnHandBundles * GbPackingEntry.BundleWeightKg;

    public DateTime EntryDate
    {
        get => _entryDate;
        set => SetProperty(ref _entryDate, value);
    }

    public StockMovementType EntryType
    {
        get => _entryType;
        set => SetProperty(ref _entryType, value);
    }

    public int EntryBundles
    {
        get => _entryBundles;
        set => SetProperty(ref _entryBundles, value);
    }

    public string? EntryNotes
    {
        get => _entryNotes;
        set => SetProperty(ref _entryNotes, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                ((Command)AddCommand).ChangeCanExecute();
            }
        }
    }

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

            var movements = await _inventoryStore.GetAllAsync();
            Movements.Clear();
            foreach (var movement in movements)
            {
                Movements.Add(movement);
            }

            OnHandBundles = await _inventoryStore.GetOnHandBundlesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load inventory: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private async Task AddAsync()
    {
        if (EntryBundles <= 0)
        {
            ErrorMessage = "Bundles must be greater than zero.";
            return;
        }

        if (EntryType == StockMovementType.Out && EntryBundles > OnHandBundles)
        {
            ErrorMessage = $"Stock out ({EntryBundles}) exceeds the bundles on hand ({OnHandBundles}).";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var movement = new GbInventoryMovement
            {
                Date = EntryDate,
                MovementType = (int)EntryType,
                Bundles = EntryBundles,
                Notes = string.IsNullOrWhiteSpace(EntryNotes) ? null : EntryNotes.Trim()
            };

            await _inventoryStore.SaveAsync(movement);

            // Reset the entry form and refresh the ledger + on-hand balance.
            EntryBundles = 0;
            EntryNotes = null;
            EntryDate = DateTime.Today;
            EntryType = StockMovementType.In;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save movement: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync(GbInventoryMovement? movement)
    {
        if (movement is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete movement",
            "Delete this stock movement? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _inventoryStore.DeleteAsync(movement.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete movement: {ex.Message}";
        }
    }
}
