namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom buyers (Module 6). Offline-only.
/// </summary>
public class GbBuyerStore
{
    private readonly AppDatabase _database;

    public GbBuyerStore(AppDatabase database) => _database = database;

    /// <summary>Returns all buyers, active first, then alphabetically by company name.</summary>
    public async Task<IReadOnlyList<GbBuyer>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbBuyer>().ToListAsync();
        return rows
            .OrderByDescending(b => b.IsActive)
            .ThenBy(b => b.CompanyName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<GbBuyer?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbBuyer>().Where(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<GbBuyer> SaveAsync(GbBuyer buyer)
    {
        var connection = await _database.GetConnectionAsync();
        if (buyer.Id == Guid.Empty)
        {
            buyer.Id = Guid.NewGuid();
        }

        buyer.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(buyer);
        return buyer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbBuyer>(id) > 0;
    }

    public async Task<int> CountAsync()
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbBuyer>().CountAsync();
    }
}
