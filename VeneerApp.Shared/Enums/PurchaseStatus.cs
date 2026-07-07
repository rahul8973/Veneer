namespace VeneerApp.Shared.Enums;

/// <summary>
/// Lifecycle stage of a grass broom purchase, from arrival at the yard through to a
/// completed, sale-ready batch.
/// </summary>
public enum PurchaseStatus
{
    /// <summary>Loose grass received from the supplier and weighed in.</summary>
    Received,

    /// <summary>Grass is drying before it can be packed.</summary>
    Drying,

    /// <summary>Dried grass is being packed into bundles.</summary>
    Packing,

    /// <summary>Packed bundles are ready to be sold.</summary>
    ReadyForSale,

    /// <summary>The batch has been fully processed and sold.</summary>
    Completed
}
