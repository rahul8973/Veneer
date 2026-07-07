using SQLite;
using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.Data;

/// <summary>
/// Owns the app-wide <see cref="SQLiteAsyncConnection"/> and ensures the order tables
/// exist. The connection is created lazily on first use and shared as a singleton so all
/// local stores operate against the same on-device database file.
/// </summary>
public class AppDatabase
{
    /// <summary>File name of the SQLite database stored in the app data directory.</summary>
    public const string DatabaseFileName = "veneerapp.db3";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly SemaphoreSlim _initLock = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    /// <summary>Absolute path to the database file for the current platform.</summary>
    public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

    /// <summary>Returns the shared connection, creating the file and tables on first access.</summary>
    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
        {
            return _connection;
        }

        await _initLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_connection is null)
            {
                var connection = new SQLiteAsyncConnection(DatabasePath, Flags);

                // Veneer business (synced buy/sell orders).
                await connection.CreateTableAsync<LocalBuyOrder>().ConfigureAwait(false);
                await connection.CreateTableAsync<LocalSellOrder>().ConfigureAwait(false);

                // Grass broom business (offline-only lifecycle tables).
                await connection.CreateTableAsync<GbSupplier>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbPurchase>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbBuyer>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbSale>().ConfigureAwait(false);

                // Grass broom daily labour (Module 3): workers, daily work/attendance, advances.
                await connection.CreateTableAsync<GbWorker>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbWorkEntry>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbWorkerAdvance>().ConfigureAwait(false);

                // Grass broom packing labour (Module 4): workers, packing entries, advances.
                await connection.CreateTableAsync<GbPackingWorker>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbPackingEntry>().ConfigureAwait(false);
                await connection.CreateTableAsync<GbPackingAdvance>().ConfigureAwait(false);

                // Grass broom inventory (Module 5): manual packed-bundle stock movements.
                await connection.CreateTableAsync<GbInventoryMovement>().ConfigureAwait(false);

                // Grass broom expenses (Module 8): manual operational expense ledger.
                await connection.CreateTableAsync<GbExpense>().ConfigureAwait(false);

                // Grass broom payments (Module 9): standalone cash/bank book of money movements.
                await connection.CreateTableAsync<GbPayment>().ConfigureAwait(false);

                _connection = connection;
            }
        }
        finally
        {
            _initLock.Release();
        }

        return _connection;
    }
}
