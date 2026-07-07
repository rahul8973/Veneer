namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom suppliers (Module 1). Offline-only: reads and
/// writes go straight to the on-device database with no sync layer.
/// </summary>
public class GbSupplierStore
{
    private readonly AppDatabase _database;

    public GbSupplierStore(AppDatabase database) => _database = database;

    /// <summary>Returns all suppliers, active first, then alphabetically by name.</summary>
    public async Task<IReadOnlyList<GbSupplier>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbSupplier>().ToListAsync();
        return rows
            .OrderByDescending(s => s.IsActive)
            .ThenBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<GbSupplier?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbSupplier>().Where(s => s.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new supplier or replaces an existing one with the same id.</summary>
    public async Task<GbSupplier> SaveAsync(GbSupplier supplier)
    {
        var connection = await _database.GetConnectionAsync();
        if (supplier.Id == Guid.Empty)
        {
            supplier.Id = Guid.NewGuid();
        }

        supplier.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(supplier);
        return supplier;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbSupplier>(id) > 0;
    }

    public async Task<int> CountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbSupplier>().CountAsync();
    }
}
