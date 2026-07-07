namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom daily-labour workers (Module 3). Offline-only:
/// reads and writes go straight to the on-device database with no sync layer.
/// </summary>
public class GbWorkerStore
{
    private readonly AppDatabase _database;

    public GbWorkerStore(AppDatabase database) => _database = database;

    /// <summary>Returns all workers, active first, then alphabetically by name.</summary>
    public async Task<IReadOnlyList<GbWorker>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorker>().ToListAsync();
        return rows
            .OrderByDescending(w => w.IsActive)
            .ThenBy(w => w.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<GbWorker?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbWorker>().Where(w => w.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new worker or replaces an existing one with the same id.</summary>
    public async Task<GbWorker> SaveAsync(GbWorker worker)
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
        return await connection.DeleteAsync<GbWorker>(id) > 0;
    }

    public async Task<int> CountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbWorker>().CountAsync();
    }
}
