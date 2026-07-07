namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// A single navigable tile on the grass-broom dashboard. Each tile maps to a module page
/// via an absolute Shell route (e.g. <c>//GbSuppliersPage</c>).
/// </summary>
public class GbDashboardTile
{
    public GbDashboardTile(string title, string glyph, string route, string accentColor)
    {
        Title = title;
        Glyph = glyph;
        Route = route;
        AccentColor = accentColor;
    }

    /// <summary>Display title, e.g. "Suppliers".</summary>
    public string Title { get; }

    /// <summary>Emoji/glyph shown on the tile.</summary>
    public string Glyph { get; }

    /// <summary>Absolute Shell route the tile navigates to.</summary>
    public string Route { get; }

    /// <summary>Accent color used for the tile background.</summary>
    public string AccentColor { get; }
}
