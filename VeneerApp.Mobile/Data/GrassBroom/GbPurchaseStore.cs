namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for grass broom purchases (Module 2). Offline-only. Also exposes
/// aggregate helpers used by the supplier ledger and the dashboard.
/// </summary>
public class GbPurchaseStore
{
    private readonly AppDatabase _database;

    public GbPurchaseStore(AppDatabase database) => _database = database;

    /// <summary>Returns all purchases, newest first.</summary>
    public async Task<IReadOnlyList<GbPurchase>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPurchase>().ToListAsync();
        return rows.OrderByDescending(p => p.PurchaseDate).ThenByDescending(p => p.CreatedAtUtc).ToList();
    }

    /// <summary>Returns purchases for a single supplier, newest first (supplier ledger/history).</summary>
    public async Task<IReadOnlyList<GbPurchase>> GetBySupplierAsync(Guid supplierId)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPurchase>().Where(p => p.SupplierId == supplierId).ToListAsync();
        return rows.OrderByDescending(p => p.PurchaseDate).ToList();
    }

    public async Task<GbPurchase?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbPurchase>().Where(p => p.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts or updates a purchase, recomputing final weight and total from the rules.</summary>
    public async Task<GbPurchase> SaveAsync(GbPurchase purchase)
    {
        var connection = await _database.GetConnectionAsync();
        if (purchase.Id == Guid.Empty)
        {
            purchase.Id = Guid.NewGuid();
        }

        // Enforce the business rules on every save so persisted totals are always consistent.
        purchase.FinalWeight = GbPurchase.ComputeFinalWeight(purchase.NetWeight);
        purchase.TotalAmount = GbPurchase.ComputeTotal(purchase.FinalWeight, purchase.PricePerKg, purchase.MiscCharges);
        purchase.UpdatedAtUtc = DateTime.UtcNow;

        await connection.InsertOrReplaceAsync(purchase);
        return purchase;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbPurchase>(id) > 0;
    }

    /// <summary>Total value of all purchases from a supplier (for the supplier ledger).</summary>
    public async Task<decimal> GetTotalPurchasedAsync(Guid supplierId)
    {
        var rows = await GetBySupplierAsync(supplierId);
        return rows.Sum(p => p.TotalAmount);
    }

    /// <summary>Outstanding amount still owed to a supplier across all their purchases.</summary>
    public async Task<decimal> GetPendingPaymentAsync(Guid supplierId)
    {
        var rows = await GetBySupplierAsync(supplierId);
        return rows.Sum(p => p.PendingAmount);
    }

    /// <summary>
    /// Total amount still payable to all suppliers across every purchase (payments summary).
    /// This is informational only and is not reconciled against the cash/bank book.
    /// </summary>
    public async Task<decimal> GetTotalPendingAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPurchase>().ToListAsync();
        return rows.Sum(p => p.PendingAmount);
    }

    /// <summary>Returns purchases whose date falls on the given day (dashboard "today" cards).</summary>
    public async Task<IReadOnlyList<GbPurchase>> GetByDateAsync(DateTime date)
    {
        var all = await GetAllAsync();
        return all.Where(p => p.PurchaseDate.Date == date.Date).ToList();
    }

    /// <summary>Returns purchases whose date falls within [from, to] (inclusive), newest first (purchase register).</summary>
    public async Task<IReadOnlyList<GbPurchase>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPurchase>().ToListAsync();
        return rows.Where(p => p.PurchaseDate.Date >= from.Date && p.PurchaseDate.Date <= to.Date)
                   .OrderByDescending(p => p.PurchaseDate)
                   .ThenByDescending(p => p.CreatedAtUtc)
                   .ToList();
    }
}
