namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom packing-labour workers (Module 4). Offline-only:
/// reads and writes go straight to the on-device database with no sync layer.
/// </summary>
public class GbPackingWorkerStore
{
    private readonly AppDatabase _database;

    public GbPackingWorkerStore(AppDatabase database) => _database = database;

    /// <summary>Returns all packing workers, active first, then alphabetically by name.</summary>
    public async Task<IReadOnlyList<GbPackingWorker>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPackingWorker>().ToListAsync();
        return rows
            .OrderByDescending(w => w.IsActive)
            .ThenBy(w => w.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<GbPackingWorker?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbPackingWorker>().Where(w => w.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new packing worker or replaces an existing one with the same id.</summary>
    public async Task<GbPackingWorker> SaveAsync(GbPackingWorker worker)
    {
        var connection = await _database.GetConnectionAsync();
        if (worker.Id == Guid.Empty)
        {
            worker.Id = Guid.NewGuid();
        }

        worker.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(worker);
        return worker;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbPackingWorker>(id) > 0;
    }

    public async Task<int> CountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbPackingWorker>().CountAsync();
    }
}
