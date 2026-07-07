using SQLite;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed supplier master for the grass broom business (Module 1). Loose grass is
/// purchased from these suppliers. Stored in the shared app database; this vertical is
/// offline-only, so there is no sync-state column.
/// </summary>
[Table("GbSuppliers")]
public class GbSupplier
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public string? Gst { get; set; }

    public string? State { get; set; }

    public string? BankDetails { get; set; }

    public string? Notes { get; set; }

    /// <summary>Whether the supplier is currently active.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
