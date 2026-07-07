namespace VeneerApp.Shared.Enums;

/// <summary>
/// Daily attendance state for a grass broom worker. Drives how much of the fixed daily
/// wage is earned for that day (Present = full, HalfDay = half, Absent = none).
/// </summary>
public enum AttendanceStatus
{
    /// <summary>Worker was present for the full day; full daily wage is earned.</summary>
    Present,

    /// <summary>Worker was present for half the day; half the daily wage is earned.</summary>
    HalfDay,

    /// <summary>Worker was absent; no daily wage is earned (bundle work is still counted).</summary>
    Absent
}
