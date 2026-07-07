using SQLite;
using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// SQLite-backed operational expense for the grass broom business (Module 8). Records a single
/// manual cash/bank outflow — transport, loading, rent, fuel, etc. — that is not already captured by
/// Purchases, Daily Labour, or Packing Labour. Stored in the shared app database; offline-only, so
/// no sync column. The <see cref="Category"/> and <see cref="PaymentMode"/> enums are persisted by
/// sqlite-net as their integer values.
/// </summary>
[Table("GbExpenses")]
public class GbExpense
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Indexed]
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>What the money was spent on.</summary>
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Miscellaneous;

    /// <summary>Expense amount (always positive).</summary>
    public decimal Amount { get; set; }

    /// <summary>Optional vendor or person the money was paid to.</summary>
    public string? Payee { get; set; }

    /// <summary>How the expense was paid.</summary>
    public PaymentMode PaymentMode { get; set; } = PaymentMode.Cash;

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Human-readable category for the ledger UI.</summary>
    [Ignore]
    public string CategoryText => Category switch
    {
        ExpenseCategory.Miscellaneous => "Miscellaneous",
        _ => Category.ToString()
    };

    /// <summary>Human-readable payment mode for the ledger UI.</summary>
    [Ignore]
    public string PaymentModeText => PaymentMode switch
    {
        PaymentMode.Upi => "UPI",
        _ => PaymentMode.ToString()
    };
}
