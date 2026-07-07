using VeneerApp.Mobile.Data;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Offline-first <see cref="ISellOrderApiClient"/> facade. Reads and writes go to the local
/// SQLite cache first so the app works without connectivity; changes are pushed to the API
/// through the <see cref="ISyncService"/> when the device is online.
/// </summary>
public class OfflineSellOrderApiClient : ISellOrderApiClient
{
    private readonly LocalSellOrderStore _local;
    private readonly ISyncService _syncService;

    public OfflineSellOrderApiClient(LocalSellOrderStore local, ISyncService syncService)
    {
        _local = local;
        _syncService = syncService;
    }

    public async Task<IReadOnlyList<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        TriggerBackgroundSync();
        return await _local.GetAllAsync();
    }

    public async Task<IReadOnlyList<SellOrder>> GetByCustomerAsync(string customer, CancellationToken cancellationToken = default)
    {
        TriggerBackgroundSync();
        return await _local.GetByCustomerAsync(customer);
    }

    public Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _local.GetByIdAsync(id);

    public async Task<SellOrder?> CreateAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        var saved = await _local.CreateAsync(order);
        await PushAsync();
        return saved;
    }

    public async Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        var result = await _local.UpdateAsync(order);
        await PushAsync();
        return result;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _local.DeleteAsync(id);
        await PushAsync();
        return result;
    }

    private async Task PushAsync()
    {
        if (_syncService.IsOnline)
        {
            await _syncService.SyncAsync();
        }
        else
        {
            await _syncService.RefreshPendingCountAsync();
        }
    }

    private void TriggerBackgroundSync()
    {
        if (!_syncService.IsOnline)
        {
            return;
        }

        // Best-effort refresh so the local cache catches up with the server; failures are ignored.
        _ = Task.Run(async () =>
        {
            try
            {
                await _syncService.SyncAsync();
            }
            catch
            {
                // Ignored: reads always succeed from the local cache.
            }
        });
    }
}
