using System.Diagnostics;
using Microsoft.Maui.Networking;
using VeneerApp.Mobile.Data;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Default <see cref="ISyncService"/>. Pushes pending local changes to the API (creating,
/// updating, and deleting orders, remapping client-generated ids to server ids on create),
/// then pulls the latest server state into the local cache. Automatically triggers a sync
/// when connectivity is restored.
/// </summary>
public class SyncService : ISyncService
{
    private readonly LocalBuyOrderStore _localBuyOrders;
    private readonly LocalSellOrderStore _localSellOrders;
    private readonly BuyOrderApiClient _remoteBuyOrders;
    private readonly SellOrderApiClient _remoteSellOrders;
    private readonly IConnectivity _connectivity;
    private readonly SemaphoreSlim _syncLock = new(1, 1);

    private int _pendingCount;

    public SyncService(
        LocalBuyOrderStore localBuyOrders,
        LocalSellOrderStore localSellOrders,
        BuyOrderApiClient remoteBuyOrders,
        SellOrderApiClient remoteSellOrders,
        IConnectivity connectivity)
    {
        _localBuyOrders = localBuyOrders;
        _localSellOrders = localSellOrders;
        _remoteBuyOrders = remoteBuyOrders;
        _remoteSellOrders = remoteSellOrders;
        _connectivity = connectivity;
    }

    public event EventHandler? Changed;

    public bool IsOnline => _connectivity.NetworkAccess == NetworkAccess.Internet;

    public int PendingCount => _pendingCount;

    public void Start() => _connectivity.ConnectivityChanged += OnConnectivityChanged;

    public async Task RefreshPendingCountAsync()
    {
        var buy = await _localBuyOrders.GetPendingCountAsync();
        var sell = await _localSellOrders.GetPendingCountAsync();
        _pendingCount = buy + sell;
        RaiseChanged();
    }

    public async Task<SyncResult> SyncAsync(CancellationToken cancellationToken = default)
    {
        if (!IsOnline)
        {
            await RefreshPendingCountAsync();
            return SyncResult.Offline;
        }

        // Only one sync at a time; if another pass is running, skip this one.
        if (!await _syncLock.WaitAsync(0, cancellationToken))
        {
            return SyncResult.Offline;
        }

        try
        {
            var (buyPushed, buyFailed) = await PushBuyOrdersAsync(cancellationToken);
            var (sellPushed, sellFailed) = await PushSellOrdersAsync(cancellationToken);
            var pulled = await PullAsync(cancellationToken);

            await RefreshPendingCountAsync();

            return new SyncResult(buyPushed + sellPushed, pulled, buyFailed + sellFailed, true);
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private async Task<(int pushed, int failed)> PushBuyOrdersAsync(CancellationToken cancellationToken)
    {
        var pending = await _localBuyOrders.GetPendingAsync();
        var pushed = 0;
        var failed = 0;

        foreach (var row in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                switch ((SyncState)row.SyncState)
                {
                    case SyncState.PendingCreate:
                        var created = await _remoteBuyOrders.CreateAsync(row.ToModel(), cancellationToken);
                        if (created is not null)
                        {
                            await _localBuyOrders.RemapCreatedAsync(row.Id, created);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    case SyncState.PendingUpdate:
                        if (await _remoteBuyOrders.UpdateAsync(row.ToModel(), cancellationToken))
                        {
                            await _localBuyOrders.MarkSyncedAsync(row.Id);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    case SyncState.PendingDelete:
                        if (await _remoteBuyOrders.DeleteAsync(row.Id, cancellationToken))
                        {
                            await _localBuyOrders.HardDeleteAsync(row.Id);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                // Leave the row pending; a later sync will retry it.
                Debug.WriteLine($"[Sync] Buy order push failed for {row.Id}: {ex.Message}");
                failed++;
            }
        }

        return (pushed, failed);
    }

    private async Task<(int pushed, int failed)> PushSellOrdersAsync(CancellationToken cancellationToken)
    {
        var pending = await _localSellOrders.GetPendingAsync();
        var pushed = 0;
        var failed = 0;

        foreach (var row in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                switch ((SyncState)row.SyncState)
                {
                    case SyncState.PendingCreate:
                        var created = await _remoteSellOrders.CreateAsync(row.ToModel(), cancellationToken);
                        if (created is not null)
                        {
                            await _localSellOrders.RemapCreatedAsync(row.Id, created);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    case SyncState.PendingUpdate:
                        if (await _remoteSellOrders.UpdateAsync(row.ToModel(), cancellationToken))
                        {
                            await _localSellOrders.MarkSyncedAsync(row.Id);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;

                    case SyncState.PendingDelete:
                        if (await _remoteSellOrders.DeleteAsync(row.Id, cancellationToken))
                        {
                            await _localSellOrders.HardDeleteAsync(row.Id);
                            pushed++;
                        }
                        else
                        {
                            failed++;
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                // Leave the row pending; a later sync will retry it.
                Debug.WriteLine($"[Sync] Sell order push failed for {row.Id}: {ex.Message}");
                failed++;
            }
        }

        return (pushed, failed);
    }

    private async Task<int> PullAsync(CancellationToken cancellationToken)
    {
        var pulled = 0;

        try
        {
            var serverBuyOrders = await _remoteBuyOrders.GetAllAsync(cancellationToken);
            foreach (var order in serverBuyOrders)
            {
                await _localBuyOrders.UpsertFromServerAsync(order);
                pulled++;
            }
        }
        catch (Exception ex)
        {
            // Ignore pull failures; local data remains available and the next sync retries.
            Debug.WriteLine($"[Sync] Buy order pull failed: {ex.Message}");
        }

        try
        {
            var serverSellOrders = await _remoteSellOrders.GetAllAsync(cancellationToken);
            foreach (var order in serverSellOrders)
            {
                await _localSellOrders.UpsertFromServerAsync(order);
                pulled++;
            }
        }
        catch (Exception ex)
        {
            // Ignore pull failures; local data remains available and the next sync retries.
            Debug.WriteLine($"[Sync] Sell order pull failed: {ex.Message}");
        }

        return pulled;
    }

    private async void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        if (e.NetworkAccess == NetworkAccess.Internet)
        {
            try
            {
                await SyncAsync();
            }
            catch (Exception ex)
            {
                // Auto-sync is best-effort; failures are surfaced on the next manual sync.
                Debug.WriteLine($"[Sync] Auto-sync on connectivity change failed: {ex.Message}");
            }
        }
        else
        {
            RaiseChanged();
        }
    }

    private void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);
}
