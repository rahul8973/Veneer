using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed purchase entry for the grass broom business (Module 2). Every purchase is
/// tied to one supplier. Weights and money use <see cref="decimal"/>; the purchase status
/// enum is stored as an integer to match the existing local-entity conventions.
/// </summary>
[Table("GbPurchases")]
public class GbPurchase
{
    /// <summary>The 2% moisture/dust deduction applied to net weight to get final weight.</summary>
    public const decimal FinalWeightFactor = 0.98m;

    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid SupplierId { get; set; }

    /// <summary>Denormalized supplier name so registers/ledgers read without a join.</summary>
    public string SupplierName { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; } = DateTime.Today;

    public string? VehicleNumber { get; set; }

    public string? DriverName { get; set; }

    public decimal GrossWeight { get; set; }

    public decimal NetWeight { get; set; }

    /// <summary>Net weight after the 2% deduction. Persisted so historical rows are stable.</summary>
    public decimal FinalWeight { get; set; }

    public decimal PricePerKg { get; set; }

    public decimal MiscCharges { get; set; }

    /// <summary>FinalWeight × PricePerKg + MiscCharges. Persisted for register totals.</summary>
    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    /// <summary>Lifecycle stage, stored as <see cref="PurchaseStatus"/> cast to int.</summary>
    public int Status { get; set; } = (int)PurchaseStatus.Received;

    /// <summary>Amount already paid to the supplier against this purchase.</summary>
    public decimal PaidAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Computes final weight from net weight using the 2% deduction rule.</summary>
    public static decimal ComputeFinalWeight(decimal netWeight) =>
        Math.Round(netWeight * FinalWeightFactor, 2, MidpointRounding.AwayFromZero);

    /// <summary>Computes the total purchase amount: final weight × rate + miscellaneous charges.</summary>
    public static decimal ComputeTotal(decimal finalWeight, decimal pricePerKg, decimal miscCharges) =>
        Math.Round(finalWeight * pricePerKg + miscCharges, 2, MidpointRounding.AwayFromZero);

    /// <summary>Outstanding balance still owed to the supplier for this purchase.</summary>
    public decimal PendingAmount => Math.Max(0, TotalAmount - PaidAmount);
}
