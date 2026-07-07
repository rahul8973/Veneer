namespace VeneerApp.Shared.Enums;

/// <summary>
/// Direction of a packed-bundle stock movement in the grass broom inventory (Module 5). Stock is
/// tracked as a manual ledger of packed bundles: an <see cref="In"/> movement increases the
/// bundles on hand (packing output, returns, opening stock), while an <see cref="Out"/> movement
/// decreases it (sales dispatch, wastage, physical-count correction).
/// </summary>
public enum StockMovementType
{
    /// <summary>Bundles added to stock; increases the on-hand balance.</summary>
    In,

    /// <summary>Bundles removed from stock; decreases the on-hand balance.</summary>
    Out
}
