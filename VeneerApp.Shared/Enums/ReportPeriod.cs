namespace VeneerApp.Shared.Enums;

/// <summary>
/// Date-range preset applied to a Grass Broom report (Reports module). Presets resolve to a
/// concrete From/To range at generation time; <see cref="Custom"/> lets the user pick an explicit
/// From and To. Weeks are treated as Monday-to-Sunday for predictable boundaries.
/// </summary>
public enum ReportPeriod
{
    /// <summary>The current day only.</summary>
    Today,

    /// <summary>The current week, Monday through today.</summary>
    ThisWeek,

    /// <summary>The current calendar month, 1st through today.</summary>
    ThisMonth,

    /// <summary>The current calendar year, Jan 1 through today.</summary>
    ThisYear,

    /// <summary>An explicit user-supplied From/To range.</summary>
    Custom
}
