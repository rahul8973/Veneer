using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the packing-worker advance ledger (Module 4). Shows every advance transaction for a
/// single packing worker together with the running outstanding balance, and lets the user record
/// a new advance given or a repayment. Advances are tracked entirely separately from weekly wages:
/// giving an advance increases the outstanding balance, and a repayment reduces it — wages are
/// never netted against this balance.
/// </summary>
public class GbPackingAdvancesViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbpackingadvances";
    public const string WorkerIdParameter = "workerId";

    private readonly GbPackingWorkerStore _workerStore;
    private readonly GbPackingAdvanceStore _advanceStore;

    private Guid _workerId;
    private string _workerName = string.Empty;
    private decimal _outstandingAdvance;
    private DateTime _entryDate = DateTime.Today;
    private AdvanceTransactionType _entryType = AdvanceTransactionType.Given;
    private decimal _entryAmount;
    private string? _entryNotes;
    private bool _isBusy;
    private string? _errorMessage;

    public GbPackingAdvancesViewModel(GbPackingWorkerStore workerStore, GbPackingAdvanceStore advanceStore)
    {
        _workerStore = workerStore;
        _advanceStore = advanceStore;
        Entries = new ObservableCollection<GbPackingAdvance>();
        AddCommand = new Command(async () => await AddAsync(), () => !IsBusy);
        DeleteCommand = new Command<GbPackingAdvance>(async entry => await DeleteAsync(entry));
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<GbPackingAdvance> Entries { get; }

    public IReadOnlyList<AdvanceTransactionType> TransactionTypes { get; } = Enum.GetValues<AdvanceTransactionType>();

    public ICommand AddCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand RefreshCommand { get; }

    public string WorkerName
    {
        get => _workerName;
        set => SetProperty(ref _workerName, value);
    }

    public decimal OutstandingAdvance
    {
        get => _outstandingAdvance;
        set => SetProperty(ref _outstandingAdvance, value);
    }

    public DateTime EntryDate
    {
        get => _entryDate;
        set => SetProperty(ref _entryDate, value);
    }

    public AdvanceTransactionType EntryType
    {
        get => _entryType;
        set => SetProperty(ref _entryType, value);
    }

    public decimal EntryAmount
    {
        get => _entryAmount;
        set => SetProperty(ref _entryAmount, value);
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
        if (query.TryGetValue(WorkerIdParameter, out var value) &&
            Guid.TryParse(Convert.ToString(value), out var id))
        {
            _workerId = id;
            await LoadAsync();
        }
    }

    public async Task LoadAsync()
    {
        try
        {
            ErrorMessage = null;

            var worker = await _workerStore.GetByIdAsync(_workerId);
            WorkerName = worker?.Name ?? "Worker";

            var entries = await _advanceStore.GetByWorkerAsync(_workerId);
            Entries.Clear();
            foreach (var entry in entries)
            {
                Entries.Add(entry);
            }

            OutstandingAdvance = await _advanceStore.GetOutstandingAsync(_workerId);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load advances: {ex.Message}";
        }
    }

    private async Task AddAsync()
    {
        if (EntryAmount <= 0)
        {
            ErrorMessage = "Amount must be greater than zero.";
            return;
        }

        if (EntryType == AdvanceTransactionType.Repaid && EntryAmount > OutstandingAdvance)
        {
            ErrorMessage = $"Repayment ({EntryAmount:N2}) exceeds the outstanding advance ({OutstandingAdvance:N2}).";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var advance = new GbPackingAdvance
            {
                WorkerId = _workerId,
                WorkerName = WorkerName,
                Date = EntryDate,
                TransactionType = (int)EntryType,
                Amount = EntryAmount,
                Notes = string.IsNullOrWhiteSpace(EntryNotes) ? null : EntryNotes.Trim()
            };

            await _advanceStore.SaveAsync(advance);

            // Reset the entry form and refresh the ledger + running balance.
            EntryAmount = 0;
            EntryNotes = null;
            EntryDate = DateTime.Today;
            EntryType = AdvanceTransactionType.Given;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save advance: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync(GbPackingAdvance? entry)
    {
        if (entry is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete entry",
            "Delete this advance ledger entry? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _advanceStore.DeleteAsync(entry.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete advance: {ex.Message}";
        }
    }
}
