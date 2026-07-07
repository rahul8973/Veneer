namespace VeneerApp.Shared.Enums;

/// <summary>
/// How a payment was made. Introduced for grass broom expenses (Module 8) and intended for reuse by
/// the Payments module (Module 9) so supplier, worker, and buyer transactions share one vocabulary.
/// Persisted as the integer value of the enum.
/// </summary>
public enum PaymentMode
{
    /// <summary>Paid in physical cash.</summary>
    Cash,

    /// <summary>Paid by bank transfer, cheque, or card.</summary>
    Bank,

    /// <summary>Paid via a UPI app (GPay, PhonePe, Paytm, etc.).</summary>
    Upi
}
