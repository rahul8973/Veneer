using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Data;

/// <summary>
/// Local SQLite persistence for sell orders. Backs the offline-first client: UI reads and
/// writes go here first, and each row tracks a <see cref="SyncState"/> so the sync engine
/// can reconcile offline changes with the API.
/// </summary>
public class LocalSellOrderStore
{
    private readonly AppDatabase _database;

    public LocalSellOrderStore(AppDatabase database) => _database = database;

    /// <summary>Returns all orders except those pending deletion, newest first.</summary>
    public async Task<IReadOnlyList<SellOrder>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<LocalSellOrder>()
            .Where(o => o.SyncState != (int)SyncState.PendingDelete)
            .ToListAsync();

        return rows
            .OrderByDescending(o => o.OrderDate)
            .Select(o => o.ToModel())
            .ToList();
    }

    /// <summary>Returns orders whose customer contains <paramref name="customer"/> (case-insensitive).</summary>
    public async Task<IReadOnlyList<SellOrder>> GetByCustomerAsync(string customer)
    {
        var all = await GetAllAsync();
        if (string.IsNullOrWhiteSpace(customer))
        {
            return all;
        }

        return all
            .Where(o => o.CustomerName.Contains(customer, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<SellOrder?> GetByIdAsync(Guid id)
    {
        var row = await GetRowAsync(id);
        return row is null || row.SyncState == (int)SyncState.PendingDelete ? null : row.ToModel();
    }

    /// <summary>Persists a new order locally, marked as a pending create.</summary>
    public async Task<SellOrder> CreateAsync(SellOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var row = LocalSellOrder.FromModel(order, SyncState.PendingCreate);
        await connection.InsertOrReplaceAsync(row);
        return row.ToModel();
    }

    /// <summary>Updates an order locally. A never-synced create stays a create; otherwise it becomes a pending update.</summary>
    public async Task<bool> UpdateAsync(SellOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(order.Id);
        var nextState = existing?.SyncState == (int)SyncState.PendingCreate
            ? SyncState.PendingCreate
            : SyncState.PendingUpdate;

        var row = LocalSellOrder.FromModel(order, nextState);
        await connection.InsertOrReplaceAsync(row);
        return true;
    }

    /// <summary>Deletes an order. A never-synced create is removed outright; otherwise it is marked pending delete.</summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(id);
        if (existing is null)
        {
            return false;
        }

        if (existing.SyncState == (int)SyncState.PendingCreate)
        {
            await connection.DeleteAsync<LocalSellOrder>(id);
            return true;
        }

        existing.SyncState = (int)SyncState.PendingDelete;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        await connection.UpdateAsync(existing);
        return true;
    }

    /// <summary>Returns rows with a pending sync operation, oldest change first.</summary>
    public async Task<IReadOnlyList<LocalSellOrder>> GetPendingAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<LocalSellOrder>()
            .Where(o => o.SyncState != (int)SyncState.Synced)
            .ToListAsync();

        return rows.OrderBy(o => o.UpdatedAtUtc).ToList();
    }

    public async Task<int> GetPendingCountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<LocalSellOrder>()
            .Where(o => o.SyncState != (int)SyncState.Synced)
            .CountAsync();
    }

    public async Task MarkSyncedAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(id);
        if (existing is null)
        {
            return;
        }

        existing.SyncState = (int)SyncState.Synced;
        await connection.UpdateAsync(existing);
    }

    /// <summary>Removes the local (client-generated) row and stores the server row as synced after a create is pushed.</summary>
    public async Task RemapCreatedAsync(Guid localId, SellOrder serverOrder)
    {
        var connection = await _database.GetConnectionAsync();
        await connection.DeleteAsync<LocalSellOrder>(localId);
        await connection.InsertOrReplaceAsync(LocalSellOrder.FromModel(serverOrder, SyncState.Synced));
    }

    public async Task HardDeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        await connection.DeleteAsync<LocalSellOrder>(id);
    }

    /// <summary>Stores a server order locally only when it is absent or already synced, so pending offline edits are never clobbered.</summary>
    public async Task UpsertFromServerAsync(SellOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(order.Id);
        if (existing is null || existing.SyncState == (int)SyncState.Synced)
        {
            await connection.InsertOrReplaceAsync(LocalSellOrder.FromModel(order, SyncState.Synced));
        }
    }

    private async Task<LocalSellOrder?> GetRowAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<LocalSellOrder>()
            .Where(o => o.Id == id)
            .FirstOrDefaultAsync();
    }
}
