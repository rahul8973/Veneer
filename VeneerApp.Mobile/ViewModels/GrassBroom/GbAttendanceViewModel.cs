using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the daily attendance register (Module 3). For a chosen <see cref="Date"/> it lists all
/// active workers, pre-filled with any existing entry for that day, and lets the user set each
/// worker's attendance status and bundles bound. Saving writes/updates one <see cref="GbWorkEntry"/>
/// per worker (skipping absent workers with no bundle work), so the day wage and contract bundle
/// earnings are captured together in a single pass.
/// </summary>
public class GbAttendanceViewModel : ObservableObject
{
    public const string Route = "gbattendance";

    private readonly GbWorkerStore _workerStore;
    private readonly GbWorkEntryStore _workEntryStore;

    private DateTime _date = DateTime.Today;
    private bool _isBusy;
    private string? _errorMessage;
    private string? _statusMessage;

    public GbAttendanceViewModel(GbWorkerStore workerStore, GbWorkEntryStore workEntryStore)
    {
        _workerStore = workerStore;
        _workEntryStore = workEntryStore;
        Rows = new ObservableCollection<GbAttendanceRow>();
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        RefreshCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<GbAttendanceRow> Rows { get; }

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

    public decimal TotalDayWages => Rows.Sum(r => r.DayWage);

    public decimal TotalBundleEarnings => Rows.Sum(r => r.BundleEarning);

    public decimal TotalEarnings => Rows.Sum(r => r.TotalEarned);

    public int TotalBundles => Rows.Sum(r => r.BundlesBound);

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
            var existing = await _workEntryStore.GetByDateAsync(Date);

            DetachRows();
            Rows.Clear();
            foreach (var worker in workers.Where(w => w.IsActive))
            {
                var entry = existing.FirstOrDefault(e => e.WorkerId == worker.Id);
                var row = new GbAttendanceRow(worker, entry);
                row.PropertyChanged += OnRowChanged;
                Rows.Add(row);
            }

            RaiseTotals();
            OnPropertyChanged(nameof(HasRows));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load attendance: {ex.Message}";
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
                var hasBundleWork = row.BundlesBound > 0;
                var isAbsentWithNoWork = row.Status == AttendanceStatus.Absent && !hasBundleWork;

                // Nothing to record for an absent worker who bound no bundles. If an entry
                // already exists for such a row (e.g. edited to absent), remove it.
                if (isAbsentWithNoWork)
                {
                    if (row.EntryId is Guid existingId)
                    {
                        await _workEntryStore.DeleteAsync(existingId);
                        row.EntryId = null;
                    }

                    continue;
                }

                var entry = new GbWorkEntry
                {
                    Id = row.EntryId ?? Guid.Empty,
                    WorkerId = row.WorkerId,
                    WorkerName = row.Name,
                    WorkDate = Date.Date,
                    Status = (int)row.Status,
                    DailyWage = row.DailyWage,
                    BundlesBound = row.BundlesBound,
                    BundleRate = row.BundleRate
                };

                var result = await _workEntryStore.SaveAsync(entry);
                row.EntryId = result.Id;
                saved++;
            }

            StatusMessage = $"Attendance saved for {saved} worker(s) on {Date:dd MMM yyyy}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save attendance: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnRowChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GbAttendanceRow.DayWage)
            or nameof(GbAttendanceRow.BundleEarning)
            or nameof(GbAttendanceRow.TotalEarned)
            or nameof(GbAttendanceRow.BundlesBound))
        {
            RaiseTotals();
        }
    }

    private void RaiseTotals()
    {
        OnPropertyChanged(nameof(TotalDayWages));
        OnPropertyChanged(nameof(TotalBundleEarnings));
        OnPropertyChanged(nameof(TotalEarnings));
        OnPropertyChanged(nameof(TotalBundles));
    }

    private void DetachRows()
    {
        foreach (var row in Rows)
        {
            row.PropertyChanged -= OnRowChanged;
        }
    }
}
