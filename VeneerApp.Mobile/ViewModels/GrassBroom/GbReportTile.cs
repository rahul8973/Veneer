namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// A single navigable tile on the Grass Broom reports hub. Each tile maps to one of the four
/// financial reports via a relative Shell route (e.g. <c>gb-report-profit-loss</c>).
/// </summary>
public sealed class GbReportTile
{
    public GbReportTile(string title, string glyph, string description, string route, string accentColor)
    {
        Title = title;
        Glyph = glyph;
        Description = description;
        Route = route;
        AccentColor = accentColor;
    }

    /// <summary>Display title, e.g. "Profit &amp; Loss".</summary>
    public string Title { get; }

    /// <summary>Emoji/glyph shown on the tile.</summary>
    public string Glyph { get; }

    /// <summary>Short description of what the report shows.</summary>
    public string Description { get; }

    /// <summary>Relative Shell route the tile navigates to.</summary>
    public string Route { get; }

    /// <summary>Accent color used for the tile.</summary>
    public string AccentColor { get; }
}
