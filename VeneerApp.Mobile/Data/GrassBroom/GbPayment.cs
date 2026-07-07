using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed cash/bank-book entry for the grass broom business (Module 9). This is an
/// independent register of actual money movements: a payment made to a supplier (cash out) or
/// a receipt collected from a buyer (cash in). It is deliberately kept separate from the
/// <c>PaidAmount</c> fields on <see cref="GbPurchase"/> and <see cref="GbSale"/> — recording a
/// payment here never rewrites those bills. The party type enum and payment mode are stored as
/// integers to match the existing local-entity conventions.
/// </summary>
[Table("GbPayments")]
public class GbPayment
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Which kind of party this entry is tagged to, stored as <see cref="PaymentPartyType"/> cast to int.</summary>
    public int PartyType { get; set; } = (int)PaymentPartyType.Supplier;

    /// <summary>Id of the supplier or buyer this payment relates to.</summary>
    [Indexed]
    public Guid PartyId { get; set; }

    /// <summary>Denormalized party name so the cash/bank book reads without a join.</summary>
    public string PartyName { get; set; } = string.Empty;

    [Indexed]
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>Transaction amount (always positive; direction is carried by <see cref="PartyType"/>).</summary>
    public decimal Amount { get; set; }

    /// <summary>How the money moved, stored as <see cref="PaymentMode"/> cast to int.</summary>
    public int PaymentMode { get; set; } = (int)Shared.Enums.PaymentMode.Cash;

    /// <summary>Optional cheque/UPI/transaction reference for reconciliation.</summary>
    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Strongly-typed accessor for the persisted <see cref="PartyType"/> integer.</summary>
    [Ignore]
    public PaymentPartyType Party
    {
        get => (PaymentPartyType)PartyType;
        set => PartyType = (int)value;
    }

    /// <summary>Strongly-typed accessor for the persisted <see cref="PaymentMode"/> integer.</summary>
    [Ignore]
    public PaymentMode Mode
    {
        get => (PaymentMode)PaymentMode;
        set => PaymentMode = (int)value;
    }

    /// <summary>True when this entry is money coming in (a buyer receipt).</summary>
    [Ignore]
    public bool IsInflow => Party == PaymentPartyType.Buyer;

    /// <summary>Signed cash effect: +amount for a buyer receipt (in), −amount for a supplier payment (out).</summary>
    [Ignore]
    public decimal SignedAmount => IsInflow ? Amount : -Amount;

    /// <summary>Human-readable direction for the cash/bank book UI.</summary>
    [Ignore]
    public string DirectionText => IsInflow ? "Received" : "Paid";

    /// <summary>Human-readable party type for the cash/bank book UI.</summary>
    [Ignore]
    public string PartyTypeText => Party == PaymentPartyType.Buyer ? "Buyer" : "Supplier";

    /// <summary>Human-readable payment mode for the cash/bank book UI.</summary>
    [Ignore]
    public string PaymentModeText => Mode.ToString();
}
