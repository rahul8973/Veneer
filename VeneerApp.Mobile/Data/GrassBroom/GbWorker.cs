using SQLite;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed daily-labour worker master for the grass broom business (Module 3). A worker
/// earns a fixed <see cref="DailyWage"/> per attended day and may additionally do contract
/// bundle-binding work paid at <see cref="BundleRate"/> per bundle. Wages are settled weekly.
/// Advances taken by the worker are tracked separately (see <see cref="GbWorkerAdvance"/>) and
/// are never mixed into the weekly wage. Offline-only: no sync-state column.
/// </summary>
[Table("GbWorkers")]
public class GbWorker
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    /// <summary>Fixed wage earned for a full present day.</summary>
    public decimal DailyWage { get; set; }

    /// <summary>Per-bundle rate paid for contract bundle-binding work.</summary>
    public decimal BundleRate { get; set; }

    public string? Notes { get; set; }

    /// <summary>Whether the worker is currently active.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
