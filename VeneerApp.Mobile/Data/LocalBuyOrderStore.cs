using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Data;

/// <summary>
/// Local SQLite persistence for buy orders. Backs the offline-first client: UI reads and
/// writes go here first, and each row tracks a <see cref="SyncState"/> so the sync engine
/// can reconcile offline changes with the API.
/// </summary>
public class LocalBuyOrderStore
{
    private readonly AppDatabase _database;

    public LocalBuyOrderStore(AppDatabase database) => _database = database;

    /// <summary>Returns all orders except those pending deletion, newest first.</summary>
    public async Task<IReadOnlyList<BuyOrder>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<LocalBuyOrder>()
            .Where(o => o.SyncState != (int)SyncState.PendingDelete)
            .ToListAsync();

        return rows
            .OrderByDescending(o => o.OrderDate)
            .Select(o => o.ToModel())
            .ToList();
    }

    /// <summary>Returns orders whose supplier contains <paramref name="supplier"/> (case-insensitive).</summary>
    public async Task<IReadOnlyList<BuyOrder>> GetBySupplierAsync(string supplier)
    {
        var all = await GetAllAsync();
        if (string.IsNullOrWhiteSpace(supplier))
        {
            return all;
        }

        return all
            .Where(o => o.SupplierName.Contains(supplier, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<BuyOrder?> GetByIdAsync(Guid id)
    {
        var row = await GetRowAsync(id);
        return row is null || row.SyncState == (int)SyncState.PendingDelete ? null : row.ToModel();
    }

    /// <summary>Persists a new order locally, marked as a pending create.</summary>
    public async Task<BuyOrder> CreateAsync(BuyOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var row = LocalBuyOrder.FromModel(order, SyncState.PendingCreate);
        await connection.InsertOrReplaceAsync(row);
        return row.ToModel();
    }

    /// <summary>Updates an order locally. A never-synced create stays a create; otherwise it becomes a pending update.</summary>
    public async Task<bool> UpdateAsync(BuyOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(order.Id);
        var nextState = existing?.SyncState == (int)SyncState.PendingCreate
            ? SyncState.PendingCreate
            : SyncState.PendingUpdate;

        var row = LocalBuyOrder.FromModel(order, nextState);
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
            await connection.DeleteAsync<LocalBuyOrder>(id);
            return true;
        }

        existing.SyncState = (int)SyncState.PendingDelete;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        await connection.UpdateAsync(existing);
        return true;
    }

    /// <summary>Returns rows with a pending sync operation, oldest change first.</summary>
    public async Task<IReadOnlyList<LocalBuyOrder>> GetPendingAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<LocalBuyOrder>()
            .Where(o => o.SyncState != (int)SyncState.Synced)
            .ToListAsync();

        return rows.OrderBy(o => o.UpdatedAtUtc).ToList();
    }

    public async Task<int> GetPendingCountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<LocalBuyOrder>()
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
    public async Task RemapCreatedAsync(Guid localId, BuyOrder serverOrder)
    {
        var connection = await _database.GetConnectionAsync();
        await connection.DeleteAsync<LocalBuyOrder>(localId);
        await connection.InsertOrReplaceAsync(LocalBuyOrder.FromModel(serverOrder, SyncState.Synced));
    }

    public async Task HardDeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        await connection.DeleteAsync<LocalBuyOrder>(id);
    }

    /// <summary>Stores a server order locally only when it is absent or already synced, so pending offline edits are never clobbered.</summary>
    public async Task UpsertFromServerAsync(BuyOrder order)
    {
        var connection = await _database.GetConnectionAsync();
        var existing = await GetRowAsync(order.Id);
        if (existing is null || existing.SyncState == (int)SyncState.Synced)
        {
            await connection.InsertOrReplaceAsync(LocalBuyOrder.FromModel(order, SyncState.Synced));
        }
    }

    private async Task<LocalBuyOrder?> GetRowAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<LocalBuyOrder>()
            .Where(o => o.Id == id)
            .FirstOrDefaultAsync();
    }
}
