namespace VeneerApp.Shared.Enums;

/// <summary>
/// Direction of a worker advance transaction in the grass broom business. Advances are
/// tracked in a ledger completely separate from weekly wages: a <see cref="Given"/> entry
/// increases the outstanding advance, a <see cref="Repaid"/> entry reduces it.
/// </summary>
public enum AdvanceTransactionType
{
    /// <summary>Money given to the worker as an advance; increases outstanding advance.</summary>
    Given,

    /// <summary>Money returned by the worker; decreases outstanding advance.</summary>
    Repaid
}
