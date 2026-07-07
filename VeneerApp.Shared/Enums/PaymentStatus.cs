namespace VeneerApp.Shared.Enums;

/// <summary>
/// Settlement state of a sale (or any receivable/payable) in the grass broom business.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Nothing has been paid yet.</summary>
    Pending,

    /// <summary>Part of the amount has been paid; a balance remains.</summary>
    Partial,

    /// <summary>The amount has been fully settled.</summary>
    Paid
}
