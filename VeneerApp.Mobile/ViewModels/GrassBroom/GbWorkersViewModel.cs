using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom daily-labour worker list (Module 3). Loads workers from local SQLite
/// and enriches each row with this week's wage (day + bundle work) and the outstanding advance,
/// which are shown as separate figures.
/// </summary>
public class GbWorkersViewModel : ObservableObject
{
    private readonly GbWorkerStore _workerStore;
    private readonly GbWorkEntryStore _workEntryStore;
    private readonly GbWorkerAdvanceStore _advanceStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbWorkersViewModel(
        GbWorkerStore workerStore,
        GbWorkEntryStore workEntryStore,
        GbWorkerAdvanceStore advanceStore)
    {
        _workerStore = workerStore;
        _workEntryStore = workEntryStore;
        _advanceStore = advanceStore;
        Workers = new ObservableCollection<GbWorkerListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbWorkerListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbWorkerListItem>(async item => await DeleteAsync(item));
        AttendanceCommand = new Command(async () => await Shell.Current.GoToAsync(GbAttendanceViewModel.Route));
        AdvancesCommand = new Command<GbWorkerListItem>(async item => await GoToAdvancesAsync(item));
    }

    public ObservableCollection<GbWorkerListItem> Workers { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand AttendanceCommand { get; }

    public ICommand AdvancesCommand { get; }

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

            var workers = await _workerStore.GetAllAsync();
            var weekStart = GbWeek.StartOfWeek(DateTime.Today);
            var weekEnd = GbWeek.EndOfWeek(DateTime.Today);

            Workers.Clear();
            foreach (var worker in workers)
            {
                var thisWeekWage = await _workEntryStore.GetEarnedBetweenAsync(worker.Id, weekStart, weekEnd);
                var thisWeekBundles = await _workEntryStore.GetBundlesBetweenAsync(worker.Id, weekStart, weekEnd);
                var outstandingAdvance = await _advanceStore.GetOutstandingAsync(worker.Id);
                Workers.Add(new GbWorkerListItem(worker, thisWeekWage, thisWeekBundles, outstandingAdvance));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load workers: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbWorkerEditViewModel.Route
            : $"{GbWorkerEditViewModel.Route}?{GbWorkerEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private static async Task GoToAdvancesAsync(GbWorkerListItem? item)
    {
        if (item is null)
        {
            return;
        }

        await Shell.Current.GoToAsync(
            $"{GbWorkerAdvancesViewModel.Route}?{GbWorkerAdvancesViewModel.WorkerIdParameter}={item.Id}");
    }

    private async Task DeleteAsync(GbWorkerListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete worker",
            $"Delete '{item.Name}'? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _workerStore.DeleteAsync(item.Id);
            Workers.Remove(item);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete worker: {ex.Message}";
        }
    }
}
