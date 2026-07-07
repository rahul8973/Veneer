using SQLite;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed packing-labour worker master for the grass broom business (Module 4). Packing
/// workers are paid purely piece-rate: a fixed <see cref="BundleRate"/> per bundle packed (each
/// bundle is <see cref="GbPackingEntry.BundleWeightKg"/> Kg). Wages are settled weekly. Advances
/// taken by the worker are tracked separately (see <see cref="GbPackingAdvance"/>) and are never
/// mixed into the weekly wage. Kept separate from daily-labour workers. Offline-only.
/// </summary>
[Table("GbPackingWorkers")]
public class GbPackingWorker
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    /// <summary>Per-bundle rate paid for packing work.</summary>
    public decimal BundleRate { get; set; }

    public string? Notes { get; set; }

    /// <summary>Whether the packing worker is currently active.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
