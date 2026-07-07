using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom packing-labour worker list (Module 4). Loads packing workers from local
/// SQLite and enriches each row with this week's wage, bundles packed this week, and the
/// outstanding advance, which are shown as separate figures.
/// </summary>
public class GbPackingWorkersViewModel : ObservableObject
{
    private readonly GbPackingWorkerStore _workerStore;
    private readonly GbPackingEntryStore _entryStore;
    private readonly GbPackingAdvanceStore _advanceStore;
    private bool _isRefreshing;
    private string? _errorMessage;

    public GbPackingWorkersViewModel(
        GbPackingWorkerStore workerStore,
        GbPackingEntryStore entryStore,
        GbPackingAdvanceStore advanceStore)
    {
        _workerStore = workerStore;
        _entryStore = entryStore;
        _advanceStore = advanceStore;
        Workers = new ObservableCollection<GbPackingWorkerListItem>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbPackingWorkerListItem>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbPackingWorkerListItem>(async item => await DeleteAsync(item));
        PackingCommand = new Command(async () => await Shell.Current.GoToAsync(GbPackingEntryViewModel.Route));
        AdvancesCommand = new Command<GbPackingWorkerListItem>(async item => await GoToAdvancesAsync(item));
    }

    public ObservableCollection<GbPackingWorkerListItem> Workers { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand PackingCommand { get; }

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
                var thisWeekWage = await _entryStore.GetEarnedBetweenAsync(worker.Id, weekStart, weekEnd);
                var thisWeekBundles = await _entryStore.GetBundlesBetweenAsync(worker.Id, weekStart, weekEnd);
                var outstandingAdvance = await _advanceStore.GetOutstandingAsync(worker.Id);
                Workers.Add(new GbPackingWorkerListItem(worker, thisWeekWage, thisWeekBundles, outstandingAdvance));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load packing workers: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbPackingWorkerEditViewModel.Route
            : $"{GbPackingWorkerEditViewModel.Route}?{GbPackingWorkerEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private static async Task GoToAdvancesAsync(GbPackingWorkerListItem? item)
    {
        if (item is null)
        {
            return;
        }

        await Shell.Current.GoToAsync(
            $"{GbPackingAdvancesViewModel.Route}?{GbPackingAdvancesViewModel.WorkerIdParameter}={item.Id}");
    }

    private async Task DeleteAsync(GbPackingWorkerListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete packing worker",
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
            ErrorMessage = $"Unable to delete packing worker: {ex.Message}";
        }
    }
}
