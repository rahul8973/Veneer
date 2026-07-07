using VeneerApp.Shared.Enums;

namespace VeneerApp.Shared.Models;

/// <summary>
/// Represents a sale (sell order) of processed veneer/logs to a customer.
/// </summary>
public class SellOrder
{
    /// <summary>Unique identifier for the sell order.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Name of the customer the goods are sold to.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Quality grade of the goods being sold.</summary>
    public LogQuality Quality { get; set; }

    /// <summary>Quantity sold, expressed in <see cref="Unit"/>.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Unit used to measure <see cref="Quantity"/>.</summary>
    public UnitOfMeasure Unit { get; set; }

    /// <summary>Price for a single <see cref="Unit"/>, expressed in <see cref="Currency"/>.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Currency used for <see cref="UnitPrice"/> and <see cref="TotalPrice"/>.</summary>
    public Currency Currency { get; set; } = Currency.NPR;

    /// <summary>Date the sell order was placed.</summary>
    public DateOnly OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    /// <summary>Optional free-form notes about the sell order.</summary>
    public string? Notes { get; set; }

    /// <summary>Total value of the sell order (<see cref="Quantity"/> multiplied by <see cref="UnitPrice"/>).</summary>
    public decimal TotalPrice => Quantity * UnitPrice;
}
