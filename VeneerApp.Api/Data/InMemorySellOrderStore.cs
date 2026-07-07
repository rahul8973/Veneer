using System.Collections.Concurrent;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Thread-safe in-memory <see cref="ISellOrderStore"/>. Used as the default backing
/// store until a real Azure Cosmos DB account is configured. Data is not persisted
/// across application restarts.
/// </summary>
public class InMemorySellOrderStore : ISellOrderStore
{
    private readonly ConcurrentDictionary<Guid, SellOrder> _orders = new();

    public Task<IReadOnlyCollection<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyCollection<SellOrder>>(_orders.Values.ToArray());

    public Task<IReadOnlyCollection<SellOrder>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<SellOrder> matches = string.IsNullOrWhiteSpace(customerName)
            ? _orders.Values.ToArray()
            : _orders.Values
                .Where(o => o.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase))
                .ToArray();

        return Task.FromResult(matches);
    }

    public Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_orders.TryGetValue(id, out var order) ? order : null);

    public Task<SellOrder> AddAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        if (order.Id == Guid.Empty)
        {
            order.Id = Guid.NewGuid();
        }

        _orders[order.Id] = order;
        return Task.FromResult(order);
    }

    public Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default)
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
