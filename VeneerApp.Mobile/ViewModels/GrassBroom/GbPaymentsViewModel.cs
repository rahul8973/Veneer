using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Backs the grass-broom cash/bank book (Module 9). Shows a read-only outstanding-balances
/// summary aggregated from existing ledgers (supplier payables, buyer receivables, worker and
/// packing advances) alongside the money-movement register. The register itself is standalone —
/// entries here never rewrite purchase/sale <c>PaidAmount</c>, so the outstanding figures are
/// informational and intentionally not reconciled against the book.
/// </summary>
public class GbPaymentsViewModel : ObservableObject
{
    private readonly GbPaymentStore _paymentStore;
    private readonly GbPurchaseStore _purchaseStore;
    private readonly GbSaleStore _saleStore;
    private readonly GbWorkerAdvanceStore _workerAdvanceStore;
    private readonly GbPackingAdvanceStore _packingAdvanceStore;

    private bool _isRefreshing;
    private decimal _todayIn;
    private decimal _todayOut;
    private decimal _monthIn;
    private decimal _monthOut;
    private decimal _supplierPayable;
    private decimal _buyerReceivable;
    private decimal _workerAdvanceOutstanding;
    private decimal _packingAdvanceOutstanding;
    private string? _errorMessage;

    public GbPaymentsViewModel(
        GbPaymentStore paymentStore,
        GbPurchaseStore purchaseStore,
        GbSaleStore saleStore,
        GbWorkerAdvanceStore workerAdvanceStore,
        GbPackingAdvanceStore packingAdvanceStore)
    {
        _paymentStore = paymentStore;
        _purchaseStore = purchaseStore;
        _saleStore = saleStore;
        _workerAdvanceStore = workerAdvanceStore;
        _packingAdvanceStore = packingAdvanceStore;

        Payments = new ObservableCollection<GbPayment>();
        RefreshCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await GoToEditAsync(null));
        EditCommand = new Command<GbPayment>(async item => await GoToEditAsync(item?.Id));
        DeleteCommand = new Command<GbPayment>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<GbPayment> Payments { get; }

    public ICommand RefreshCommand { get; }

    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }

    public ICommand DeleteCommand { get; }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    /// <summary>Money received today (buyer receipts).</summary>
    public decimal TodayIn
    {
        get => _todayIn;
        set => SetProperty(ref _todayIn, value);
    }

    /// <summary>Money paid out today (supplier payments).</summary>
    public decimal TodayOut
    {
        get => _todayOut;
        set => SetProperty(ref _todayOut, value);
    }

    /// <summary>Money received this month (buyer receipts).</summary>
    public decimal MonthIn
    {
        get => _monthIn;
        set => SetProperty(ref _monthIn, value);
    }

    /// <summary>Money paid out this month (supplier payments).</summary>
    public decimal MonthOut
    {
        get => _monthOut;
        set => SetProperty(ref _monthOut, value);
    }

    /// <summary>Total still payable to all suppliers across every purchase.</summary>
    public decimal SupplierPayable
    {
        get => _supplierPayable;
        set => SetProperty(ref _supplierPayable, value);
    }

    /// <summary>Total still receivable from all buyers across every sale.</summary>
    public decimal BuyerReceivable
    {
        get => _buyerReceivable;
        set => SetProperty(ref _buyerReceivable, value);
    }

    /// <summary>Total outstanding daily-labour advances across all workers.</summary>
    public decimal WorkerAdvanceOutstanding
    {
        get => _workerAdvanceOutstanding;
        set => SetProperty(ref _workerAdvanceOutstanding, value);
    }

    /// <summary>Total outstanding packing-labour advances across all packing workers.</summary>
    public decimal PackingAdvanceOutstanding
    {
        get => _packingAdvanceOutstanding;
        set => SetProperty(ref _packingAdvanceOutstanding, value);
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

            var payments = await _paymentStore.GetAllAsync();

            Payments.Clear();
            foreach (var payment in payments)
            {
                Payments.Add(payment);
            }

            TodayIn = payments.Where(p => p.IsInflow && p.Date.Date == today).Sum(p => p.Amount);
            TodayOut = payments.Where(p => !p.IsInflow && p.Date.Date == today).Sum(p => p.Amount);
            MonthIn = payments.Where(p => p.IsInflow && p.Date.Date >= monthStart).Sum(p => p.Amount);
            MonthOut = payments.Where(p => !p.IsInflow && p.Date.Date >= monthStart).Sum(p => p.Amount);

            // Read-only outstanding summary aggregated from the existing ledgers.
            SupplierPayable = await _purchaseStore.GetTotalPendingAsync();
            BuyerReceivable = await _saleStore.GetTotalOutstandingAsync();
            WorkerAdvanceOutstanding = await _workerAdvanceStore.GetTotalOutstandingAsync();
            PackingAdvanceOutstanding = await _packingAdvanceStore.GetTotalOutstandingAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to load payments: {ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private static async Task GoToEditAsync(Guid? id)
    {
        var route = id is null
            ? GbPaymentEditViewModel.Route
            : $"{GbPaymentEditViewModel.Route}?{GbPaymentEditViewModel.IdParameter}={id}";
        await Shell.Current.GoToAsync(route);
    }

    private async Task DeleteAsync(GbPayment? item)
    {
        if (item is null)
        {
            return;
        }

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Delete payment",
            $"Delete this {item.DirectionText.ToLowerInvariant()} entry of {item.Amount:N2} for {item.PartyName}? This cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirm)
        {
            return;
        }

        try
        {
            await _paymentStore.DeleteAsync(item.Id);
            Payments.Remove(item);

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            TodayIn = Payments.Where(p => p.IsInflow && p.Date.Date == today).Sum(p => p.Amount);
            TodayOut = Payments.Where(p => !p.IsInflow && p.Date.Date == today).Sum(p => p.Amount);
            MonthIn = Payments.Where(p => p.IsInflow && p.Date.Date >= monthStart).Sum(p => p.Amount);
            MonthOut = Payments.Where(p => !p.IsInflow && p.Date.Date >= monthStart).Sum(p => p.Amount);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to delete payment: {ex.Message}";
        }
    }
}
