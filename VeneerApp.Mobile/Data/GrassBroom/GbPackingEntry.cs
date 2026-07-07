using SQLite;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed packing entry for one grass broom packing worker on one day (Module 4). Packing
/// is paid piece-rate: earnings are <see cref="BundlesPacked"/> × <see cref="BundleRate"/>. The
/// per-bundle rate is snapshotted from the worker at entry time so historical earnings stay stable
/// if the rate changes later. Each bundle weighs <see cref="BundleWeightKg"/> Kg, which lets the
/// packed weight be derived for inventory/reporting. Wages are settled weekly.
/// </summary>
[Table("GbPackingEntries")]
public class GbPackingEntry
{
    /// <summary>Standard packed-bundle weight in kilograms.</summary>
    public const decimal BundleWeightKg = 50m;

    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid WorkerId { get; set; }

    /// <summary>Denormalized worker name so registers/ledgers read without a join.</summary>
    public string WorkerName { get; set; } = string.Empty;

    /// <summary>Packing day (date component only is significant).</summary>
    [Indexed]
    public DateTime WorkDate { get; set; } = DateTime.Today;

    /// <summary>Number of bundles packed on this day.</summary>
    public int BundlesPacked { get; set; }

    /// <summary>Per-bundle rate snapshotted from the worker at entry time.</summary>
    public decimal BundleRate { get; set; }

    /// <summary>BundlesPacked × BundleRate, persisted for register totals.</summary>
    public decimal TotalEarned { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Packing earning: bundles packed × per-bundle rate.</summary>
    public static decimal ComputeTotal(int bundlesPacked, decimal bundleRate) =>
        Math.Round(bundlesPacked * bundleRate, 2, MidpointRounding.AwayFromZero);

    /// <summary>Packed weight represented by a bundle count, in kilograms.</summary>
    public static decimal ComputePackedWeight(int bundlesPacked) => bundlesPacked * BundleWeightKg;

    /// <summary>Total packed weight for this entry, in kilograms.</summary>
    public decimal PackedWeightKg => ComputePackedWeight(BundlesPacked);
}
