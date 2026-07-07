namespace VeneerApp.Mobile.Services;

/// <summary>
/// Coordinates synchronization between the on-device SQLite cache and the API.
/// Pushes offline changes (creates/updates/deletes), pulls the latest server state, and
/// automatically syncs when connectivity is restored.
/// </summary>
public interface ISyncService
{
    /// <summary>True when the device currently has internet access.</summary>
    bool IsOnline { get; }

    /// <summary>Number of local changes waiting to be pushed to the server.</summary>
    int PendingCount { get; }

    /// <summary>Raised after a sync completes or the pending count/online state changes.</summary>
    event EventHandler? Changed;

    /// <summary>Begins listening for connectivity changes to trigger automatic syncs.</summary>
    void Start();

    /// <summary>Recomputes the pending count from the local stores and notifies listeners.</summary>
    Task RefreshPendingCountAsync();

    /// <summary>Pushes pending local changes then pulls the latest server state. No-op when offline.</summary>
    Task<SyncResult> SyncAsync(CancellationToken cancellationToken = default);
}
