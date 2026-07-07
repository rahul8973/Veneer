using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Client contract for the VeneerApp sell-order endpoints.
/// </summary>
public interface ISellOrderApiClient
{
    Task<IReadOnlyList<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SellOrder>> GetByCustomerAsync(string customer, CancellationToken cancellationToken = default);

    Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SellOrder?> CreateAsync(SellOrder order, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
