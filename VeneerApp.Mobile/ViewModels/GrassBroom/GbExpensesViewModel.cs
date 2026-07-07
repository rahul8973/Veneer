using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom expense list (Module 8). Loads the manual expense ledger from local SQLite
/// and surfaces the running today/this-month totals. Expenses are operational cash/bank outflows
/// (transport, loading, rent, fuel, etc.) that are tracked separately from wages, advances, and
/// supplier payments.
/// </summary>
public class GbExpensesViewModel : ObservableObject
{
    private readonly GbExpenseStore _expenseStore;
    private bool _isRefreshing;
    private decimal _todayTotal;
    private decimal _monthTotal;
    private string? _errorMessage;

    public GbExpensesViewModel(GbExpenseStore expenseStore)
    {
        _expenseStore = expenseStore;
        Expenses = new ObservableCollection<GbExpense>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbExpense>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbExpense>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbExpense> Expenses { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    /// <summary>Total expenses recorded today.</summary>
    public decimal TodayTotal
    {
        get => _todayTotal;
        set => SetProperty(ref _todayTotal, value);
    }

    /// <summary>Total expenses recorded in the current calendar month.</summary>
    public decimal MonthTotal
    {
        get => _monthTotal;
        set => SetProperty(ref _monthTotal, value);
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

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var expenses = await _expenseStore.GetAllAsync();

            Expenses.Clear();
            foreach (var expense in expenses)
            {
                Expenses.Add(expense);
            }

            TodayTotal = expenses.Where(e => e.Date.Date == today).Sum(e => e.Amount);
            MonthTotal = expenses.Where(e => e.Date.Date >= monthStart).Sum(e => e.Amount);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load expenses: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbExpenseEditViewModel.Route
            : $"{GbExpenseEditViewModel.Route}?{GbExpenseEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbExpense? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete expense",
            $"Delete this {item.CategoryText} expense of {item.Amount:N2}? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _expenseStore.DeleteAsync(item.Id);
            Expenses.Remove(item);

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            TodayTotal = Expenses.Where(e => e.Date.Date == today).Sum(e => e.Amount);
            MonthTotal = Expenses.Where(e => e.Date.Date >= monthStart).Sum(e => e.Amount);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete expense: {ex.Message}";
        }
    }
}
