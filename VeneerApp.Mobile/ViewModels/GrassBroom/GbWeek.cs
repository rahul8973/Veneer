namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Helpers for the grass broom weekly wage cycle. Workers are paid weekly, so wage rollups
/// use a Monday-to-Sunday week containing a given date.
/// </summary>
public static class GbWeek
{
    /// <summary>Returns the Monday (00:00) of the week that contains <paramref name="date"/>.</summary>
    public static DateTime StartOfWeek(DateTime date)
    {
        var diff = ((int)date.DayOfWeek + 6) % 7; // days since Monday
        return date.Date.AddDays(-diff);
    }

    /// <summary>Returns the Sunday of the week that contains <paramref name="date"/>.</summary>
    public static DateTime EndOfWeek(DateTime date) => StartOfWeek(date).AddDays(6);
}
