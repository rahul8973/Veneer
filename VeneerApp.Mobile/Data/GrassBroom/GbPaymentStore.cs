using VeneerApp.Shared.Enums;

namespace VeneerApp.Mobile.Data.GrassBroom;

/// <summary>
/// Local SQLite persistence for the grass broom cash/bank book (Module 9). Offline-only. This
/// store owns actual money-movement records (supplier payments out, buyer receipts in) and is
/// intentionally independent of the <c>PaidAmount</c> fields on purchases and sales — writing a
/// payment here never mutates those bills. Aggregate helpers surface the in/out totals used by
/// the payments page summary.
/// </summary>
public class GbPaymentStore
{
    private readonly AppDatabase _database;

    public GbPaymentStore(AppDatabase database) => _database = database;

    /// <summary>Returns all payment entries, newest first.</summary>
    public async Task<IReadOnlyList<GbPayment>> GetAllAsync()
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPayment>().ToListAsync();
        return rows.OrderByDescending(p => p.Date).ThenByDescending(p => p.CreatedAtUtc).ToList();
    }

    /// <summary>Returns payment entries for a single party (supplier or buyer), newest first.</summary>
    public async Task<IReadOnlyList<GbPayment>> GetByPartyAsync(Guid partyId)
    {
        var connection = await _database.GetConnectionAsync();
        var rows = await connection.Table<GbPayment>().Where(p => p.PartyId == partyId).ToListAsync();
        return rows.OrderByDescending(p => p.Date).ToList();
    }

    public async Task<GbPayment?> GetByIdAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.Table<GbPayment>().Where(p => p.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>Inserts a new payment entry or replaces an existing one with the same id.</summary>
    public async Task<GbPayment> SaveAsync(GbPayment payment)
    {
        var connection = await _database.GetConnectionAsync();
        if (payment.Id == Guid.Empty)
        {
            payment.Id = Guid.NewGuid();
        }

        payment.UpdatedAtUtc = DateTime.UtcNow;
        await connection.InsertOrReplaceAsync(payment);
        return payment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var connection = await _database.GetConnectionAsync();
        return await connection.DeleteAsync<GbPayment>(id) > 0;
    }

    /// <summary>Total money received in (buyer receipts) between two dates, inclusive.</summary>
    public async Task<decimal> GetTotalInAsync(DateTime from, DateTime to)
    {
        var rows = await GetAllAsync();
        return rows
            .Where(p => p.Party == PaymentPartyType.Buyer && p.Date.Date >= from.Date && p.Date.Date <= to.Date)
            .Sum(p => p.Amount);
    }

    /// <summary>Total money paid out (supplier payments) between two dates, inclusive.</summary>
    public async Task<decimal> GetTotalOutAsync(DateTime from, DateTime to)
    {
        var rows = await GetAllAsync();
        return rows
            .Where(p => p.Party == PaymentPartyType.Supplier && p.Date.Date >= from.Date && p.Date.Date <= to.Date)
            .Sum(p => p.Amount);
    }
}
