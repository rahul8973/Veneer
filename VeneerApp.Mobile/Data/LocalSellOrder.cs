using SQLite;
using VeneerApp.Shared.Enums;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Data;

/// <summary>
/// SQLite-backed local representation of a <see cref="SellOrder"/>. Enums are stored as
/// integers and <see cref="OrderDate"/> as a <see cref="DateTime"/> because sqlite-net
/// does not support <see cref="DateOnly"/>. Carries a <see cref="SyncState"/> flag so the
/// sync engine can push offline changes to the API.
/// </summary>
[Table("SellOrders")]
public class LocalSellOrder
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int Quality { get; set; }

    public decimal Quantity { get; set; }

    public int Unit { get; set; }

    public decimal UnitPrice { get; set; }

    public int Currency { get; set; }

    public DateTime OrderDate { get; set; }

    public string? Notes { get; set; }

    /// <summary>Pending sync operation for this row; <see cref="SyncState.Synced"/> when up to date.</summary>
    public int SyncState { get; set; }

    /// <summary>UTC timestamp of the last local modification, used to order sync operations.</summary>
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public static LocalSellOrder FromModel(SellOrder order, SyncState state) => new()
    {
        Id = order.Id == Guid.Empty ? Guid.NewGuid() : order.Id,
        CustomerName = order.CustomerName,
        Quality = (int)order.Quality,
        Quantity = order.Quantity,
        Unit = (int)order.Unit,
        UnitPrice = order.UnitPrice,
        Currency = (int)order.Currency,
        OrderDate = order.OrderDate.ToDateTime(TimeOnly.MinValue),
        Notes = order.Notes,
        SyncState = (int)state,
        UpdatedAtUtc = DateTime.UtcNow
    };

    public SellOrder ToModel() => new()
    {
        Id = Id,
        CustomerName = CustomerName,
        Quality = (LogQuality)Quality,
        Quantity = Quantity,
        Unit = (UnitOfMeasure)Unit,
        UnitPrice = UnitPrice,
        Currency = (Currency)Currency,
        OrderDate = DateOnly.FromDateTime(OrderDate),
        Notes = Notes
    };
}
