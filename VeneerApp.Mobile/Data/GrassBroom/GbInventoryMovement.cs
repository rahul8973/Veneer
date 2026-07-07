using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed packed-bundle stock movement for the grass broom inventory (Module 5). Stock is
/// tracked as a manual ledger of packed bundles only: a <see cref="StockMovementType.In"/> entry
/// increases the bundles on hand (packing output, returns, opening stock) and a
/// <see cref="StockMovementType.Out"/> entry decreases it (sales dispatch, wastage, physical-count
/// correction). The on-hand balance is the running sum of In minus Out across all movements. Each
/// bundle weighs <see cref="GbPackingEntry.BundleWeightKg"/> Kg, so the weight of any movement and
/// the on-hand weight are derived from the bundle count.
/// </summary>
[Table("GbInventoryMovements")]
public class GbInventoryMovement
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>Direction of the movement, stored as <see cref="StockMovementType"/> cast to int.</summary>
    public int MovementType { get; set; } = (int)StockMovementType.In;

    /// <summary>Bundle count for this movement (always positive; direction is carried by <see cref="MovementType"/>).</summary>
    public int Bundles { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Signed effect on the on-hand balance: +bundles if stock in, −bundles if stock out.</summary>
    public int SignedBundles => (StockMovementType)MovementType == StockMovementType.In
        ? Bundles
        : -Bundles;

    /// <summary>True when this entry adds stock (display helper).</summary>
    [Ignore]
    public bool IsIn => (StockMovementType)MovementType == StockMovementType.In;

    /// <summary>Human-readable movement direction for the ledger UI.</summary>
    [Ignore]
    public string TypeText => IsIn ? "Stock In" : "Stock Out";

    /// <summary>Weight represented by this movement's bundles, in kilograms.</summary>
    [Ignore]
    public decimal WeightKg => Bundles * GbPackingEntry.BundleWeightKg;
}
