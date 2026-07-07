using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Abstraction over sell-order persistence so the API can run against an in-memory
/// store (default / no Azure subscription) or Azure Cosmos DB when configured.
/// </summary>
public interface ISellOrderStore
{
    /// <summary>Returns all sell orders.</summary>
    Task<IReadOnlyCollection<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns sell orders whose customer name matches <paramref name="customerName"/> (case-insensitive, partial match).</summary>
    Task<IReadOnlyCollection<SellOrder>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default);

    /// <summary>Returns the sell order with the given id, or <c>null</c> when not found.</summary>
    Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds a sell order, assigning a new id when one is not already set.</summary>
    Task<SellOrder> AddAsync(SellOrder order, CancellationToken cancellationToken = default);

    /// <summary>Replaces an existing sell order. Returns <c>false</c> when the id is unknown.</summary>
    Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default);

    /// <summary>Removes the sell order with the given id. Returns <c>false</c> when not found.</summary>
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
