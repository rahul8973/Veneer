namespace VeneerApp.Mobile.Services;

/// <summary>
/// The business verticals the app supports. Chosen on the landing page before sign-in and
/// used to decide which shell (and data flow) to load after authentication.
/// </summary>
public enum BusinessType
{
    /// <summary>The original veneer peeling business (synced buy/sell orders).</summary>
    Veneer,

    /// <summary>The grass broom business (offline SQLite lifecycle management).</summary>
    GrassBroom
}
