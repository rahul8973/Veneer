using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed daily work entry for one grass broom worker on one day (Module 3). Captures
/// both parts of a worker's earning for the day:
/// <list type="bullet">
/// <item>Attendance (<see cref="Status"/>) drives the fixed day wage: Present = full daily wage,
/// HalfDay = half, Absent = none.</item>
/// <item>Contract bundle-binding (<see cref="BundlesBound"/> × <see cref="BundleRate"/>) is paid
/// on top of the day wage regardless of attendance.</item>
/// </list>
/// The daily wage and bundle rate are snapshotted from the worker at entry time so historical
/// earnings stay stable if the worker's rates change later. One entry per worker per day.
/// </summary>
[Table("GbWorkEntries")]
public class GbWorkEntry
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid WorkerId { get; set; }

    /// <summary>Denormalized worker name so registers/ledgers read without a join.</summary>
    public string WorkerName { get; set; } = string.Empty;

    /// <summary>Work day (date component only is significant).</summary>
    [Indexed]
    public DateTime WorkDate { get; set; } = DateTime.Today;

    /// <summary>Attendance for the day, stored as <see cref="AttendanceStatus"/> cast to int.</summary>
    public int Status { get; set; } = (int)AttendanceStatus.Present;

    /// <summary>Fixed daily wage snapshotted from the worker at entry time.</summary>
    public decimal DailyWage { get; set; }

    /// <summary>Number of bundles bound on this day as contract work (0 if none).</summary>
    public int BundlesBound { get; set; }

    /// <summary>Per-bundle rate snapshotted from the worker at entry time.</summary>
    public decimal BundleRate { get; set; }

    /// <summary>Attendance-adjusted day wage + bundle earning, persisted for register totals.</summary>
    public decimal TotalEarned { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Fraction of the daily wage earned for the given attendance status.</summary>
    public static decimal AttendanceFactor(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Present => 1m,
        AttendanceStatus.HalfDay => 0.5m,
        _ => 0m
    };

    /// <summary>Day wage earned after applying the attendance factor.</summary>
    public static decimal ComputeDayWage(AttendanceStatus status, decimal dailyWage) =>
        Math.Round(dailyWage * AttendanceFactor(status), 2, MidpointRounding.AwayFromZero);

    /// <summary>Contract bundle earning: bundles bound × per-bundle rate.</summary>
    public static decimal ComputeBundleEarning(int bundlesBound, decimal bundleRate) =>
        Math.Round(bundlesBound * bundleRate, 2, MidpointRounding.AwayFromZero);

    /// <summary>Total earned for the day: attendance-adjusted day wage + bundle earning.</summary>
    public static decimal ComputeTotal(AttendanceStatus status, decimal dailyWage, int bundlesBound, decimal bundleRate) =>
        ComputeDayWage(status, dailyWage) + ComputeBundleEarning(bundlesBound, bundleRate);

    /// <summary>Attendance-adjusted day wage for this entry (uses persisted rate).</summary>
    public decimal DayWage => ComputeDayWage((AttendanceStatus)Status, DailyWage);

    /// <summary>Contract bundle earning for this entry (uses persisted rate).</summary>
    public decimal BundleEarning => ComputeBundleEarning(BundlesBound, BundleRate);
}
