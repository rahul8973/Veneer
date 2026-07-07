using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the expense add/edit form (Module 8). Presents a category picker and a payment-mode picker.
/// When an <see cref="IdParameter"/> is supplied via navigation it loads the existing expense;
/// otherwise it starts a new one.
/// </summary>
public class GbExpenseEditViewModel : ObservableObject, IQueryAttributable
{
    public const string Route = "gbexpenseedit";
    public const string IdParameter = "id";

    private readonly GbExpenseStore _expenseStore;

    private Guid? _id;
    private string _title = "New Expense";
    private DateTime _date = DateTime.Today;
    private ExpenseCategory _category = ExpenseCategory.Transport;
    private decimal _amount;
    private string? _payee;
    private PaymentMode _paymentMode = PaymentMode.Cash;
    private string? _notes;
    private bool _isBusy;
    private string? _errorMessage;

    public GbExpenseEditViewModel(GbExpenseStore expenseStore)
    {
        _expenseStore = expenseStore;
        SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public IReadOnlyList<ExpenseCategory> Categories { get; } = Enum.GetValues<ExpenseCategory>();

    public IReadOnlyList<PaymentMode> PaymentModes { get; } = Enum.GetValues<PaymentMode>();

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    public ExpenseCategory Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public decimal Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public string? Payee
    {
        get => _payee;
        set => SetProperty(ref _payee, value);
    }

    public PaymentMode PaymentMode
    {
        get => _paymentMode;
        set => SetProperty(ref _paymentMode, value);
    }

    public string? Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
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
        var expense = await _expenseStore.GetByIdAsync(id);
        if (expense is null)
        {
            return;
        }

        _id = expense.Id;
        Title = "Edit Expense";
        Date = expense.Date;
        Category = expense.Category;
        Amount = expense.Amount;
        Payee = expense.Payee;
        PaymentMode = expense.PaymentMode;
        Notes = expense.Notes;
    }

    private async Task SaveAsync()
    {
        ErrorMessage = Validate();
        if (HasError)
        {
            return;
        }

        var expense = new GbExpense
        {
            Id = _id ?? Guid.Empty,
            Date = Date,
            Category = Category,
            Amount = Amount,
            Payee = Trim(Payee),
            PaymentMode = PaymentMode,
            Notes = Trim(Notes)
        };

        try
        {
            IsBusy = true;
            await _expenseStore.SaveAsync(expense);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to save expense: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private string? Validate()
    {
        if (Amount <= 0)
        {
            return "Amount must be greater than zero.";
        }

        return null;
    }

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
