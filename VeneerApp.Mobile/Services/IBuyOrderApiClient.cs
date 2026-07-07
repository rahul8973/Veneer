using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Client contract for the VeneerApp buy-order endpoints.
/// </summary>
public interface IBuyOrderApiClient
{
    Task<IReadOnlyList<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BuyOrder>> GetBySupplierAsync(string supplier, CancellationToken cancellationToken = default);

    Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<BuyOrder?> CreateAsync(BuyOrder order, CancellationToken cancellationToken = default);

    /// <summary>Creates a buy order from a natural-language command using the API's GenAI endpoint.</summary>
    Task<BuyOrder?> CreateFromVoiceAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>Runs a natural-language query (e.g. "orders from Ram Timber") via the API's GenAI endpoint.</summary>
    Task<BuyOrderQueryResponse?> QueryByVoiceAsync(string text, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
