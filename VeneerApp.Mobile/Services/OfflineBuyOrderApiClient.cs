using VeneerApp.Mobile.Data;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Offline-first <see cref="IBuyOrderApiClient"/> facade. Reads and writes go to the local
/// SQLite cache first so the app works without connectivity; changes are pushed to the API
/// through the <see cref="ISyncService"/> when the device is online. Voice features require
/// connectivity because they rely on the server's GenAI endpoints.
/// </summary>
public class OfflineBuyOrderApiClient : IBuyOrderApiClient
{
    private readonly LocalBuyOrderStore _local;
    private readonly BuyOrderApiClient _remote;
    private readonly ISyncService _syncService;

    public OfflineBuyOrderApiClient(
        LocalBuyOrderStore local,
        BuyOrderApiClient remote,
        ISyncService syncService)
    {
        _local = local;
        _remote = remote;
        _syncService = syncService;
    }

    public async Task<IReadOnlyList<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        TriggerBackgroundSync();
        return await _local.GetAllAsync();
    }

    public async Task<IReadOnlyList<BuyOrder>> GetBySupplierAsync(string supplier, CancellationToken cancellationToken = default)
    {
        TriggerBackgroundSync();
        return await _local.GetBySupplierAsync(supplier);
    }

    public Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _local.GetByIdAsync(id);

    public async Task<BuyOrder?> CreateAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        var saved = await _local.CreateAsync(order);
        await PushAsync();
        return saved;
    }

    public async Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default)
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

    public async Task<BuyOrder?> CreateFromVoiceAsync(string text, CancellationToken cancellationToken = default)
    {
        if (!_syncService.IsOnline)
        {
            throw new InvalidOperationException(
                "Voice add needs an internet connection. Please add the order manually while offline.");
        }

        var created = await _remote.CreateFromVoiceAsync(text, cancellationToken);
        if (created is not null)
        {
            await _local.UpsertFromServerAsync(created);
            await _syncService.RefreshPendingCountAsync();
        }

        return created;
    }

    public async Task<BuyOrderQueryResponse?> QueryByVoiceAsync(string text, CancellationToken cancellationToken = default)
    {
        if (!_syncService.IsOnline)
        {
            throw new InvalidOperationException(
                "Voice search needs an internet connection. Use the supplier search box while offline.");
        }

        return await _remote.QueryByVoiceAsync(text, cancellationToken);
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
