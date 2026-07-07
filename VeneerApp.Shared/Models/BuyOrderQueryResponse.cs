namespace VeneerApp.Shared.Models;

/// <summary>
/// Result of interpreting a natural-language query (e.g. "show me all orders from Ram Timber").
/// </summary>
/// <param name="SupplierName">The supplier the query was understood to filter on, or <c>null</c> when no supplier was detected.</param>
/// <param name="Summary">A short, human-readable summary of what was understood/returned.</param>
/// <param name="Orders">The buy orders matching the interpreted query.</param>
public record BuyOrderQueryResponse(
    string? SupplierName,
    string Summary,
    IReadOnlyList<BuyOrder> Orders);
