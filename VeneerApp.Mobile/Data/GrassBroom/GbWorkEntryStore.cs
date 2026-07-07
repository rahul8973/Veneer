using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom daily work entries (Module 3). Offline-only. Also
/// exposes helpers for the attendance screen (per-day lookups), the worker ledger, and the
/// weekly wage rollup used for weekly payments.
/// </summary>
public class GbWorkEntryStore
{
    private readonly AppDatabase _database;

    public GbWorkEntryStore(AppDatabase database) => _database = database;

    /// <summary>Returns all work entries, newest first.</summary>
    public async Task<IReadOnlyList<GbWorkEntry>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorkEntry>().ToListAsync();
        return rows.OrderByDescending(e => e.WorkDate).ThenByDescending(e => e.CreatedAtUtc).ToList();
    }

    /// <summary>Returns work entries for a single worker, newest first (worker ledger/history).</summary>
    public async Task<IReadOnlyList<GbWorkEntry>> GetByWorkerAsync(Guid workerId)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorkEntry>().Where(e => e.WorkerId == workerId).ToListAsync();
        return rows.OrderByDescending(e => e.WorkDate).ToList();
    }

    /// <summary>Returns all work entries recorded on a specific day (attendance register).</summary>
    public async Task<IReadOnlyList<GbWorkEntry>> GetByDateAsync(DateTime date)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorkEntry>().ToListAsync();
        return rows.Where(e => e.WorkDate.Date == date.Date)
                   .OrderBy(e => e.WorkerName, StringComparer.OrdinalIgnoreCase)
                   .ToList();
    }

    /// <summary>Returns the single entry for a worker on a given day, if one exists.</summary>
    public async Task<GbWorkEntry?> GetByWorkerAndDateAsync(Guid workerId, DateTime date)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorkEntry>().Where(e => e.WorkerId == workerId).ToListAsync();
        return rows.FirstOrDefault(e => e.WorkDate.Date == date.Date);
    }

    /// <summary>Returns work entries whose date falls within [from, to] (inclusive), newest first.</summary>
    public async Task<IReadOnlyList<GbWorkEntry>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbWorkEntry>().ToListAsync();
        return rows.Where(e => e.WorkDate.Date >= from.Date && e.WorkDate.Date <= to.Date)
                   .OrderByDescending(e => e.WorkDate)
                   .ToList();
    }

    public async Task<GbWorkEntry?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbWorkEntry>().Where(e => e.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts or updates a work entry, recomputing the total earned from the rules.</summary>
    public async Task<GbWorkEntry> SaveAsync(GbWorkEntry entry)
    {
        var connection = await _database.GetConnectionAsync();
        if (entry.Id == Guid.Empty)
        {
            entry.Id = Guid.NewGuid();
        }

        // Enforce the business rules on every save so persisted totals are always consistent.
        entry.TotalEarned = GbWorkEntry.ComputeTotal(
            (AttendanceStatus)entry.Status, entry.DailyWage, entry.BundlesBound, entry.BundleRate);
        entry.UpdatedAtUtc = DateTime.UtcNow;

        await connection.InsertOrReplaceAsync(entry);
        return entry;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbWorkEntry>(id) > 0;
    }

    /// <summary>Total wage earned by a worker across all their entries (day wages + bundle work).</summary>
    public async Task<decimal> GetTotalEarnedAsync(Guid workerId)
    {
        var rows = await GetByWorkerAsync(workerId);
        return rows.Sum(e => e.TotalEarned);
    }

    /// <summary>Total wage earned by a worker within a date range (weekly wage rollup).</summary>
    public async Task<decimal> GetEarnedBetweenAsync(Guid workerId, DateTime from, DateTime to)
    {
        var rows = await GetByWorkerAsync(workerId);
        return rows.Where(e => e.WorkDate.Date >= from.Date && e.WorkDate.Date <= to.Date)
                   .Sum(e => e.TotalEarned);
    }

    /// <summary>Total bundles bound by a worker within a date range (contract work summary).</summary>
    public async Task<int> GetBundlesBetweenAsync(Guid workerId, DateTime from, DateTime to)
    {
        var rows = await GetByWorkerAsync(workerId);
        return rows.Where(e => e.WorkDate.Date >= from.Date && e.WorkDate.Date <= to.Date)
                   .Sum(e => e.BundlesBound);
    }
}
