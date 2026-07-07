using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed packing-worker advance ledger entry for the grass broom business (Module 4).
/// Advances are tracked completely separately from weekly packing wages — a
/// <see cref="AdvanceTransactionType.Given"/> entry increases the worker's outstanding advance,
/// and a <see cref="AdvanceTransactionType.Repaid"/> entry (money the worker pays back) reduces
/// it. Weekly wage payouts never touch this ledger. The remaining advance balance is the running
/// sum of Given minus Repaid across all entries.
/// </summary>
[Table("GbPackingAdvances")]
public class GbPackingAdvance
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public Guid WorkerId { get; set; }

    /// <summary>Denormalized worker name so the advance ledger reads without a join.</summary>
    public string WorkerName { get; set; } = string.Empty;

    [Indexed]
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>Direction of the transaction, stored as <see cref="AdvanceTransactionType"/> cast to int.</summary>
    public int TransactionType { get; set; } = (int)AdvanceTransactionType.Given;

    /// <summary>Transaction amount (always positive; direction is carried by <see cref="TransactionType"/>).</summary>
    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Signed effect on the outstanding advance balance: +amount if given, −amount if repaid.</summary>
    public decimal SignedAmount => (AdvanceTransactionType)TransactionType == AdvanceTransactionType.Given
        ? Amount
        : -Amount;

    /// <summary>True when this entry is an advance given to the worker (display helper).</summary>
    [Ignore]
    public bool IsGiven => (AdvanceTransactionType)TransactionType == AdvanceTransactionType.Given;

    /// <summary>Human-readable transaction direction for the ledger UI.</summary>
    [Ignore]
    public string TypeText => IsGiven ? "Advance Given" : "Repaid";
}
