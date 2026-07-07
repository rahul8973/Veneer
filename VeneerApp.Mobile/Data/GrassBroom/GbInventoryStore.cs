namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom packed-bundle stock movements (Module 5). Offline-only.
/// The bundles on hand is the running sum of every movement's signed bundle count (In adds, Out
/// subtracts). Inventory is a fully manual ledger: it is never derived from purchases, packing, or
/// sales.
/// </summary>
public class GbInventoryStore
{
    private readonly AppDatabase _database;

    public GbInventoryStore(AppDatabase database) => _database = database;

    /// <summary>Returns all stock movements, newest first (the inventory ledger).</summary>
    public async Task<IReadOnlyList<GbInventoryMovement>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbInventoryMovement>().ToListAsync();
        return rows.OrderByDescending(m => m.Date).ThenByDescending(m => m.CreatedAtUtc).ToList();
    }

    /// <summary>Returns movements whose date falls within [from, to] (inclusive), newest first.</summary>
    public async Task<IReadOnlyList<GbInventoryMovement>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbInventoryMovement>().ToListAsync();
        return rows.Where(m => m.Date.Date >= from.Date && m.Date.Date <= to.Date)
                   .OrderByDescending(m => m.Date)
                   .ToList();
    }

    public async Task<GbInventoryMovement?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbInventoryMovement>().Where(m => m.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new stock movement or replaces an existing one with the same id.</summary>
    public async Task<GbInventoryMovement> SaveAsync(GbInventoryMovement movement)
    {
        var connection = await _database.GetConnectionAsync();
        if (movement.Id == Guid.Empty)
        {
            movement.Id = Guid.NewGuid();
        }

        movement.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(movement);
        return movement;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbInventoryMovement>(id) > 0;
    }

    /// <summary>
    /// Bundles currently on hand: sum of In minus sum of Out across every movement. Never returns a
    /// negative value (an over-issue is clamped to zero).
    /// </summary>
    public async Task<int> GetOnHandBundlesAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbInventoryMovement>().ToListAsync();
        return Math.Max(0, rows.Sum(m => m.SignedBundles));
    }
}
