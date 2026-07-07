using System.Collections.Concurrent;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Thread-safe in-memory <see cref="IBuyOrderStore"/>. Used as the default backing
/// store until a real Azure Cosmos DB account is configured. Data is not persisted
/// across application restarts.
/// </summary>
public class InMemoryBuyOrderStore : IBuyOrderStore
{
    private readonly ConcurrentDictionary<Guid, BuyOrder> _orders = new();

    public Task<IReadOnlyCollection<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyCollection<BuyOrder>>(_orders.Values.ToArray());

    public Task<IReadOnlyCollection<BuyOrder>> GetBySupplierAsync(string supplierName, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<BuyOrder> matches = string.IsNullOrWhiteSpace(supplierName)
            ? _orders.Values.ToArray()
            : _orders.Values
                .Where(o => o.SupplierName.Contains(supplierName, StringComparison.OrdinalIgnoreCase))
                .ToArray();

        return Task.FromResult(matches);
    }

    public Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_orders.TryGetValue(id, out var order) ? order : null);

    public Task<BuyOrder> AddAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        if (order.Id == Guid.Empty)
        {
            order.Id = Guid.NewGuid();
        }

        _orders[order.Id] = order;
        return Task.FromResult(order);
    }

    public Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        if (!_orders.ContainsKey(order.Id))
        {
            return Task.FromResult(false);
        }

        _orders[order.Id] = order;
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_orders.TryRemove(id, out _));
}
