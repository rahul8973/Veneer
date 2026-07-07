using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Abstraction over buy-order persistence so the API can run against an in-memory
/// store (default / no Azure subscription) or Azure Cosmos DB when configured.
/// </summary>
public interface IBuyOrderStore
{
    /// <summary>Returns all buy orders.</summary>
    Task<IReadOnlyCollection<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns buy orders whose supplier name matches <paramref name="supplierName"/> (case-insensitive, partial match).</summary>
    Task<IReadOnlyCollection<BuyOrder>> GetBySupplierAsync(string supplierName, CancellationToken cancellationToken = default);

    /// <summary>Returns the buy order with the given id, or <c>null</c> when not found.</summary>
    Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds a buy order, assigning a new id when one is not already set.</summary>
    Task<BuyOrder> AddAsync(BuyOrder order, CancellationToken cancellationToken = default);

    /// <summary>Replaces an existing buy order. Returns <c>false</c> when the id is unknown.</summary>
    Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default);

    /// <summary>Removes the buy order with the given id. Returns <c>false</c> when not found.</summary>
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
