using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the daily packing register (Module 4). For a chosen <see cref="Date"/> it lists all
/// active packing workers, pre-filled with any existing entry for that day, and lets the user
/// enter each worker's bundles packed. Saving writes/updates one <see cref="GbPackingEntry"/> per
/// worker (skipping workers who packed nothing), so a full day's piece-rate earnings are captured
/// in a single pass.
/// </summary>
public class GbPackingEntryViewModel : ObservableObject
{
    public const string Route = "gbpackingentry";

    private readonly GbPackingWorkerStore _workerStore;
    private readonly GbPackingEntryStore _entryStore;

    private DateTime _date = DateTime.Today;
    private bool _isBusy;
    private string? _errorMessage;
    private string? _statusMessage;

    public GbPackingEntryViewModel(GbPackingWorkerStore workerStore, GbPackingEntryStore entryStore)
    {
        _workerStore = workerStore;
        _entryStore = entryStore;
        Rows = new ObservableCollection<GbPackingRow>();
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<GbPackingRow> Rows { get; }

    public ICommand SaveCommand { get; }

    public ICommand RefreshCommand { get; }

    public DateTime Date
    {
        get => _date;
        set
        {
            if (SetProperty(ref _date, value))
            {
                // Reload the register whenever the selected day changes.
                _ = LoadAsync();
            }
        }
    }

    public decimal TotalEarnings => Rows.Sum(r => r.TotalEarned);

    public int TotalBundles => Rows.Sum(r => r.BundlesPacked);

    public decimal TotalPackedWeight => Rows.Sum(r => r.PackedWeightKg);

    public bool HasRows => Rows.Count > 0;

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

    public string? StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(HasStatus));
            }
        }
    }

    public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

    public async Task LoadAsync()
    {
        try
        {
            ErrorMessage = null;
            StatusMessage = null;

            var workers = await _workerStore.GetAllAsync();
            var existing = await _entryStore.GetByDateAsync(Date);

            DetachRows();
            Rows.Clear();
            foreach (var worker in workers.Where(w => w.IsActive))
            {
                var entry = existing.FirstOrDefault(e => e.WorkerId == worker.Id);
                var row = new GbPackingRow(worker, entry);
                row.PropertyChanged += OnRowChanged;
                Rows.Add(row);
            }

            RaiseTotals();
            OnPropertyChanged(nameof(HasRows));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load packing register: {ex.Message}";
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            StatusMessage = null;

            var saved = 0;
            foreach (var row in Rows)
            {
                // Nothing to record for a worker who packed no bundles. If an entry already
                // exists for such a row (e.g. edited down to zero), remove it.
                if (row.BundlesPacked <= 0)
                {
                    if (row.EntryId is Guid existingId)
                    {
                        await _entryStore.DeleteAsync(existingId);
                        row.EntryId = null;
                    }

                    continue;
                }

                var entry = new GbPackingEntry
                {
                    Id = row.EntryId ?? Guid.Empty,
                    WorkerId = row.WorkerId,
                    WorkerName = row.Name,
                    WorkDate = Date.Date,
                    BundlesPacked = row.BundlesPacked,
                    BundleRate = row.BundleRate
                };

                var result = await _entryStore.SaveAsync(entry);
                row.EntryId = result.Id;
                saved++;
            }

            StatusMessage = $"Packing saved for {saved} worker(s) on {Date:dd MMM yyyy}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save packing register: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GbPackingRow.BundlesPacked)
            or nameof(GbPackingRow.TotalEarned)
            or nameof(GbPackingRow.PackedWeightKg))
        {
            RaiseTotals();
        }
    }

    private void RaiseTotals()
    {
        OnPropertyChanged(nameof(TotalEarnings));
        OnPropertyChanged(nameof(TotalBundles));
        OnPropertyChanged(nameof(TotalPackedWeight));
    }

    private void DetachRows()
    {
        foreach (var row in Rows)
        {
            row.PropertyChanged -= OnRowChanged;
        }
    }
}
