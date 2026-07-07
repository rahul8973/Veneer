namespace VeneerApp.Shared.Enums;

/// <summary>
/// The kind of party a Grass Broom cash/bank-book payment entry is tagged against (Module 9).
/// This drives the money direction of the entry: a <see cref="Supplier"/> payment is cash going
/// out (we pay the supplier for grass), while a <see cref="Buyer"/> payment is cash coming in
/// (a buyer pays us for packed bundles). Persisted as the integer value of the enum.
/// </summary>
public enum PaymentPartyType
{
    /// <summary>A supplier we pay for grass — money flows out (outflow).</summary>
    Supplier,

    /// <summary>A buyer who pays us for packed bundles — money flows in (inflow).</summary>
    Buyer
}
