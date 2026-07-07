using VeneerApp.Shared.Enums;

namespace VeneerApp.Shared.Models;

/// <summary>
/// Represents a purchase (buy order) of wooden logs from a supplier.
/// </summary>
public class BuyOrder
{
    /// <summary>Unique identifier for the buy order.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Name of the supplier the logs are purchased from.</summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>Quality grade of the logs being purchased.</summary>
    public LogQuality Quality { get; set; }

    /// <summary>Quantity of logs ordered, expressed in <see cref="Unit"/>.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Unit used to measure <see cref="Quantity"/>.</summary>
    public UnitOfMeasure Unit { get; set; }

    /// <summary>Price for a single <see cref="Unit"/>, expressed in <see cref="Currency"/>.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Currency used for <see cref="UnitPrice"/> and <see cref="TotalPrice"/>.</summary>
    public Currency Currency { get; set; } = Currency.NPR;

    /// <summary>Date the buy order was placed.</summary>
    public DateOnly OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    /// <summary>Optional free-form notes about the buy order.</summary>
    public string? Notes { get; set; }

    /// <summary>Total cost of the buy order (<see cref="Quantity"/> multiplied by <see cref="UnitPrice"/>).</summary>
    public decimal TotalPrice => Quantity * UnitPrice;
}
