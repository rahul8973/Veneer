using SQLite;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed buyer master for the grass broom business (Module 6). Packed bundles are
/// sold to these buyers. Stored in the shared app database; offline-only, so no sync column.
/// </summary>
[Table("GbBuyers")]
public class GbBuyer
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string CompanyName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? Gst { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
