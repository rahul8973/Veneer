namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// A single on-screen row in a Grass Broom report (Reports module). Reports are read-only and
/// derived from the existing SQLite ledgers, so a line is a lightweight display record rather than
/// a persisted entity. Columns are intentionally generic so the same type serves the profit &amp;
/// loss statement, the purchase/sales registers, and the expense breakdown:
/// <list type="bullet">
///   <item><description><see cref="Label"/> — the primary caption (a date, a category, a party, or a P&amp;L line).</description></item>
///   <item><description><see cref="Detail"/> — an optional secondary caption (supplier/buyer name, invoice number).</description></item>
///   <item><description><see cref="Amount"/> — the primary money value (total).</description></item>
///   <item><description><see cref="SecondaryAmount"/> — an optional second money value (paid/received).</description></item>
///   <item><description><see cref="TertiaryAmount"/> — an optional third money value (pending/outstanding).</description></item>
/// </list>
/// </summary>
public sealed class GbReportLine
{
    /// <summary>Primary caption for the row.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Optional secondary caption (party name, invoice number, etc.).</summary>
    public string? Detail { get; init; }

    /// <summary>Primary money value (e.g. total amount).</summary>
    public decimal Amount { get; init; }

    /// <summary>Optional second money value (e.g. paid/received).</summary>
    public decimal? SecondaryAmount { get; init; }

    /// <summary>Optional third money value (e.g. pending/outstanding).</summary>
    public decimal? TertiaryAmount { get; init; }

    /// <summary>
    /// When true the row is a subtotal/total/net line and should be styled with emphasis
    /// (bold) in the report pages.
    /// </summary>
    public bool IsEmphasized { get; init; }

    public string AmountText => Amount.ToString("N2");

    public string SecondaryAmountText => SecondaryAmount?.ToString("N2") ?? string.Empty;

    public string TertiaryAmountText => TertiaryAmount?.ToString("N2") ?? string.Empty;

    public bool HasDetail => !string.IsNullOrEmpty(Detail);

    public bool HasSecondary => SecondaryAmount.HasValue;

    public bool HasTertiary => TertiaryAmount.HasValue;
}
