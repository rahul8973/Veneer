using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed sales entry for the grass broom business (Module 7). Records a sale of
/// packed bundles to a buyer. The sale total is net weight × rate + miscellaneous charges;
/// the payment status enum is stored as an integer to match local-entity conventions.
/// </summary>
[Table("GbSales")]
public class GbSale
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid BuyerId { get; set; }

    /// <summary>Denormalized buyer name so registers/ledgers read without a join.</summary>
    public string BuyerName { get; set; } = string.Empty;

    public string? InvoiceNumber { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.Today;

    public string? VehicleNumber { get; set; }

    public decimal GrossWeight { get; set; }

    public decimal NetWeight { get; set; }

    public decimal PricePerKg { get; set; }

    public decimal MiscCharges { get; set; }

    /// <summary>NetWeight × PricePerKg + MiscCharges. Persisted for register totals.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Amount already received from the buyer against this sale.</summary>
    public decimal PaidAmount { get; set; }

    /// <summary>Settlement state, stored as <see cref="PaymentStatus"/> cast to int.</summary>
    public int PaymentStatus { get; set; } = (int)Shared.Enums.PaymentStatus.Pending;

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Computes the total sale amount: net weight × rate + miscellaneous charges.</summary>
    public static decimal ComputeTotal(decimal netWeight, decimal pricePerKg, decimal miscCharges) =>
        Math.Round(netWeight * pricePerKg + miscCharges, 2, MidpointRounding.AwayFromZero);

    /// <summary>Outstanding balance still due from the buyer for this sale.</summary>
    public decimal OutstandingAmount => Math.Max(0, TotalAmount - PaidAmount);
}
