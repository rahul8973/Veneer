namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom packing-worker advances (Module 4). Offline-only.
/// The outstanding advance for a worker is the running sum of every entry's signed amount
/// (Given adds, Repaid subtracts). This ledger is kept strictly separate from weekly wages.
/// </summary>
public class GbPackingAdvanceStore
{
    private readonly AppDatabase _database;

    public GbPackingAdvanceStore(AppDatabase database) => _database = database;

    /// <summary>Returns all advance entries, newest first.</summary>
    public async Task<IReadOnlyList<GbPackingAdvance>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPackingAdvance>().ToListAsync();
        return rows.OrderByDescending(a => a.Date).ThenByDescending(a => a.CreatedAtUtc).ToList();
    }

    /// <summary>Returns advance entries for a single worker, newest first (advance ledger).</summary>
    public async Task<IReadOnlyList<GbPackingAdvance>> GetByWorkerAsync(Guid workerId)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPackingAdvance>().Where(a => a.WorkerId == workerId).ToListAsync();
        return rows.OrderByDescending(a => a.Date).ToList();
    }

    public async Task<GbPackingAdvance?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbPackingAdvance>().Where(a => a.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new advance entry or replaces an existing one with the same id.</summary>
    public async Task<GbPackingAdvance> SaveAsync(GbPackingAdvance advance)
    {
        var connection = await _database.GetConnectionAsync();
        if (advance.Id == Guid.Empty)
        {
            advance.Id = Guid.NewGuid();
        }

        advance.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(advance);
        return advance;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbPackingAdvance>(id) > 0;
    }

    /// <summary>
    /// Outstanding advance still owed by a worker: sum of Given minus sum of Repaid. Never
    /// returns a negative value (over-repayment is clamped to zero).
    /// </summary>
    public async Task<decimal> GetOutstandingAsync(Guid workerId)
    {
        var rows = await GetByWorkerAsync(workerId);
        return Math.Max(0, rows.Sum(a => a.SignedAmount));
    }

    /// <summary>Outstanding advance across all packing workers (dashboard / payments summary).</summary>
    public async Task<decimal> GetTotalOutstandingAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPackingAdvance>().ToListAsync();
        return rows.GroupBy(a => a.WorkerId)
                   .Sum(g => Math.Max(0, g.Sum(a => a.SignedAmount)));
    }
}
