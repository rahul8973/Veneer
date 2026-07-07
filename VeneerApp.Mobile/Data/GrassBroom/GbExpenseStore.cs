using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom operational expenses (Module 8). Offline-only. Provides
/// the expense ledger plus aggregate helpers (period totals and per-category breakdown) used by the
/// expense list summary and the dashboard's monthly figures.
/// </summary>
public class GbExpenseStore
{
    private readonly AppDatabase _database;

    public GbExpenseStore(AppDatabase database) => _database = database;

    /// <summary>Returns all expenses, newest first (the expense ledger).</summary>
    public async Task<IReadOnlyList<GbExpense>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbExpense>().ToListAsync();
        return rows.OrderByDescending(e => e.Date).ThenByDescending(e => e.CreatedAtUtc).ToList();
    }

    /// <summary>Returns expenses whose date falls within [from, to] (inclusive), newest first.</summary>
    public async Task<IReadOnlyList<GbExpense>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbExpense>().ToListAsync();
        return rows.Where(e => e.Date.Date >= from.Date && e.Date.Date <= to.Date)
                   .OrderByDescending(e => e.Date)
                   .ThenByDescending(e => e.CreatedAtUtc)
                   .ToList();
    }

    public async Task<GbExpense?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbExpense>().Where(e => e.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new expense or replaces an existing one with the same id.</summary>
    public async Task<GbExpense> SaveAsync(GbExpense expense)
    {
        var connection = await _database.GetConnectionAsync();
        if (expense.Id == Guid.Empty)
        {
            expense.Id = Guid.NewGuid();
        }

        expense.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(expense);
        return expense;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbExpense>(id) > 0;
    }

    /// <summary>Total expense amount recorded within [from, to] (inclusive).</summary>
    public async Task<decimal> GetTotalBetweenAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbExpense>().ToListAsync();
        return rows.Where(e => e.Date.Date >= from.Date && e.Date.Date <= to.Date)
                   .Sum(e => e.Amount);
    }

    /// <summary>
    /// Per-category expense totals within [from, to] (inclusive), largest first. Used for the
    /// expense list breakdown and reporting.
    /// </summary>
    public async Task<IReadOnlyList<(ExpenseCategory Category, decimal Total)>> GetTotalsByCategoryAsync(
        DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbExpense>().ToListAsync();
        return rows.Where(e => e.Date.Date >= from.Date && e.Date.Date <= to.Date)
                   .GroupBy(e => e.Category)
                   .Select(g => (Category: g.Key, Total: g.Sum(e => e.Amount)))
                   .OrderByDescending(x => x.Total)
                   .ToList();
    }
}
