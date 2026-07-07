using VeneerApp.Mobile.Data.GrassBroom;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Observable row on the daily attendance register (Module 3). Represents one worker on the
/// selected day: the picked attendance status and the number of bundles bound. Recomputes the
/// day wage, bundle earning, and total live as the user edits, so the register footer can show
/// running totals. Carries the existing entry id (if any) so saving updates rather than duplicates.
/// </summary>
public class GbAttendanceRow : ObservableObject
{
    private AttendanceStatus _status;
    private int _bundlesBound;

    public GbAttendanceRow(GbWorker worker, GbWorkEntry? existing)
    {
        Worker = worker;
        EntryId = existing?.Id;
        _status = existing is null ? AttendanceStatus.Present : (AttendanceStatus)existing.Status;
        _bundlesBound = existing?.BundlesBound ?? 0;
    }

    public GbWorker Worker { get; }

    /// <summary>Id of the existing work entry for this worker/day, or null when none exists yet.</summary>
    public Guid? EntryId { get; set; }

    public Guid WorkerId => Worker.Id;

    public string Name => Worker.Name;

    public decimal DailyWage => Worker.DailyWage;

    public decimal BundleRate => Worker.BundleRate;

    /// <summary>The attendance statuses offered in the row picker.</summary>
    public IReadOnlyList<AttendanceStatus> Statuses { get; } = Enum.GetValues<AttendanceStatus>();

    public AttendanceStatus Status
    {
        get => _status;
        set
        {
            if (SetProperty(ref _status, value))
            {
                OnPropertyChanged(nameof(DayWage));
                OnPropertyChanged(nameof(TotalEarned));
            }
        }
    }

    public int BundlesBound
    {
        get => _bundlesBound;
        set
        {
            if (SetProperty(ref _bundlesBound, value))
            {
                OnPropertyChanged(nameof(BundleEarning));
                OnPropertyChanged(nameof(TotalEarned));
            }
        }
    }

    /// <summary>Attendance-adjusted day wage: full / half / none of the daily wage.</summary>
    public decimal DayWage => GbWorkEntry.ComputeDayWage(Status, DailyWage);

    /// <summary>Contract bundle earning: bundles × per-bundle rate.</summary>
    public decimal BundleEarning => GbWorkEntry.ComputeBundleEarning(BundlesBound, BundleRate);

    /// <summary>Total earned by this worker on the day: day wage + bundle earning.</summary>
    public decimal TotalEarned => DayWage + BundleEarning;
}
