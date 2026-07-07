using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Services;

/// <summary>The interpreted intent of a natural-language buy-order query.</summary>
/// <param name="SupplierName">Detected supplier to filter on, or <c>null</c> for "all orders".</param>
public record BuyOrderQueryIntent(string? SupplierName);

/// <summary>
/// Turns natural-language (voice) text into structured buy-order operations using GenAI.
/// </summary>
public interface IBuyOrderAiService
{
    /// <summary>Parses free-form text into a <see cref="BuyOrder"/> to be created.</summary>
    Task<BuyOrder> ParseBuyOrderAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>Interprets a free-form query, extracting the supplier to filter on (if any).</summary>
    Task<BuyOrderQueryIntent> InterpretQueryAsync(string text, CancellationToken cancellationToken = default);
}
