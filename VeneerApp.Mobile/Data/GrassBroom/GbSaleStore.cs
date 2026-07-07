namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom sales (Module 7). Offline-only. Exposes aggregate
/// helpers used by the buyer ledger and the dashboard.
/// </summary>
public class GbSaleStore
{
    private readonly AppDatabase _database;

    public GbSaleStore(AppDatabase database) => _database = database;

    /// <summary>Returns all sales, newest first.</summary>
    public async Task<IReadOnlyList<GbSale>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbSale>().ToListAsync();
        return rows.OrderByDescending(s => s.SaleDate).ThenByDescending(s => s.CreatedAtUtc).ToList();
    }

    /// <summary>Returns sales for a single buyer, newest first (buyer ledger/history).</summary>
    public async Task<IReadOnlyList<GbSale>> GetByBuyerAsync(Guid buyerId)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbSale>().Where(s => s.BuyerId == buyerId).ToListAsync();
        return rows.OrderByDescending(s => s.SaleDate).ToList();
    }

    public async Task<GbSale?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbSale>().Where(s => s.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts or updates a sale, recomputing the total from the rule.</summary>
    public async Task<GbSale> SaveAsync(GbSale sale)
    {
        var connection = await _database.GetConnectionAsync();
        if (sale.Id == Guid.Empty)
        {
            sale.Id = Guid.NewGuid();
        }

        sale.TotalAmount = GbSale.ComputeTotal(sale.NetWeight, sale.PricePerKg, sale.MiscCharges);
        sale.UpdatedAtUtc = DateTime.UtcNow;

        await connection.InsertOrReplaceAsync(sale);
        return sale;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbSale>(id) > 0;
    }

    /// <summary>Total value of all sales to a buyer (for the buyer ledger).</summary>
    public async Task<decimal> GetTotalSoldAsync(Guid buyerId)
    {
        var rows = await GetByBuyerAsync(buyerId);
        return rows.Sum(s => s.TotalAmount);
    }

    /// <summary>Outstanding amount still due from a buyer across all their sales.</summary>
    public async Task<decimal> GetOutstandingAsync(Guid buyerId)
    {
        var rows = await GetByBuyerAsync(buyerId);
        return rows.Sum(s => s.OutstandingAmount);
    }

    /// <summary>
    /// Total amount still receivable from all buyers across every sale (payments summary).
    /// This is informational only and is not reconciled against the cash/bank book.
    /// </summary>
    public async Task<decimal> GetTotalOutstandingAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbSale>().ToListAsync();
        return rows.Sum(s => s.OutstandingAmount);
    }

    /// <summary>Returns sales whose date falls on the given day (dashboard "today" cards).</summary>
    public async Task<IReadOnlyList<GbSale>> GetByDateAsync(DateTime date)
    {
        var all = await GetAllAsync();
        return all.Where(s => s.SaleDate.Date == date.Date).ToList();
    }

    /// <summary>Returns sales whose date falls within [from, to] (inclusive), newest first (sales register).</summary>
    public async Task<IReadOnlyList<GbSale>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbSale>().ToListAsync();
        return rows.Where(s => s.SaleDate.Date >= from.Date && s.SaleDate.Date <= to.Date)
                   .OrderByDescending(s => s.SaleDate)
                   .ThenByDescending(s => s.CreatedAtUtc)
                   .ToList();
    }
}
