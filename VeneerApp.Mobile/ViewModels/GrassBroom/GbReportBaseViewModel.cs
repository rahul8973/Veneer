using System.Collections.ObjectModel;
using System.Windows.Input;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Shared base for the four Grass Broom financial reports (Reports module). Owns the date-range
/// selection (preset periods plus a custom From/To) and the Generate/refresh command; concrete
/// reports override <see cref="BuildReportAsync"/> to query the existing SQLite ledgers and fill
/// <see cref="Lines"/>. Reports are read-only — they never write to the database.
/// </summary>
public abstract class GbReportBaseViewModel : ObservableObject
{
    private ReportPeriod _period = ReportPeriod.ThisMonth;
    private DateTime _customFrom = DateTime.Today.AddDays(-30);
    private DateTime _customTo = DateTime.Today;
    private bool _isBusy;
    private bool _hasGenerated;
    private string? _errorMessage;
    private string _rangeText = string.Empty;

    protected GbReportBaseViewModel()
    {
        Lines = new ObservableCollection<GbReportLine>();
        GenerateCommand = new Command(async () => await GenerateAsync());
    }

    /// <summary>The report rows rendered on screen.</summary>
    public ObservableCollection<GbReportLine> Lines { get; }

    /// <summary>Regenerates the report for the current period selection.</summary>
    public ICommand GenerateCommand { get; }

    /// <summary>The available presets, bound to a picker.</summary>
    public IReadOnlyList<ReportPeriod> Periods { get; } = new[]
    {
        ReportPeriod.Today,
        ReportPeriod.ThisWeek,
        ReportPeriod.ThisMonth,
        ReportPeriod.ThisYear,
        ReportPeriod.Custom
    };

    /// <summary>Human-readable title shown at the top of the report page.</summary>
    public abstract string Title { get; }

    /// <summary>
    /// Caption for the second money column (e.g. "Paid"). Null hides the column header — used by
    /// single-value reports like Profit &amp; Loss and the Expense Report.
    /// </summary>
    public virtual string? SecondaryColumnLabel => null;

    /// <summary>Caption for the third money column (e.g. "Pending"). Null hides the column header.</summary>
    public virtual string? TertiaryColumnLabel => null;

    /// <summary>True when the report shows a second money column.</summary>
    public bool HasSecondaryColumn => SecondaryColumnLabel is not null;

    /// <summary>True when the report shows a third money column.</summary>
    public bool HasTertiaryColumn => TertiaryColumnLabel is not null;

    public ReportPeriod Period
    {
        get => _period;
        set
        {
            if (SetProperty(ref _period, value))
            {
                OnPropertyChanged(nameof(IsCustom));
            }
        }
    }

    /// <summary>True when the custom From/To editors should be shown.</summary>
    public bool IsCustom => Period == ReportPeriod.Custom;

    public DateTime CustomFrom
    {
        get => _customFrom;
        set => SetProperty(ref _customFrom, value);
    }

    public DateTime CustomTo
    {
        get => _customTo;
        set => SetProperty(ref _customTo, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    /// <summary>True once the report has been generated at least once (controls empty-state text).</summary>
    public bool HasGenerated
    {
        get => _hasGenerated;
        set => SetProperty(ref _hasGenerated, value);
    }

    /// <summary>The resolved date range, e.g. "01 Jan 2025 – 31 Jan 2025".</summary>
    public string RangeText
    {
        get => _rangeText;
        set => SetProperty(ref _rangeText, value);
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

    /// <summary>Resolves the selected preset (or custom values) to a concrete inclusive [from, to] range.</summary>
    public (DateTime From, DateTime To) ResolveRange()
    {
        var today = DateTime.Today;
        return Period switch
        {
            ReportPeriod.Today => (today, today),
            ReportPeriod.ThisWeek => (StartOfWeek(today), today),
            ReportPeriod.ThisMonth => (new DateTime(today.Year, today.Month, 1), today),
            ReportPeriod.ThisYear => (new DateTime(today.Year, 1, 1), today),
            ReportPeriod.Custom => Normalize(CustomFrom, CustomTo),
            _ => (new DateTime(today.Year, today.Month, 1), today)
        };
    }

    /// <summary>Runs the report: resolves the range, clears prior rows, and delegates to the concrete report.</summary>
    public async Task GenerateAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var (from, to) = ResolveRange();
            RangeText = $"{from:dd MMM yyyy} – {to:dd MMM yyyy}";

            Lines.Clear();
            var lines = await BuildReportAsync(from, to);
            foreach (var line in lines)
            {
                Lines.Add(line);
            }

            HasGenerated = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unable to generate report: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Concrete reports build their rows here from the SQLite ledgers for the given range.</summary>
    protected abstract Task<IReadOnlyList<GbReportLine>> BuildReportAsync(DateTime from, DateTime to);

    private static (DateTime From, DateTime To) Normalize(DateTime from, DateTime to) =>
        from.Date <= to.Date ? (from.Date, to.Date) : (to.Date, from.Date);

    private static DateTime StartOfWeek(DateTime date)
    {
        // Monday-based week to match the labour weekly-pay conventions used elsewhere.
        int diff = (7 + (int)date.DayOfWeek - (int)DayOfWeek.Monday) % 7;
        return date.Date.AddDays(-diff);
    }
}
