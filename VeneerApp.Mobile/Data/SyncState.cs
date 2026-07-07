namespace VeneerApp.Mobile.Data;

/// <summary>
/// Tracks the synchronization status of a locally stored order relative to the server.
/// Rows that are not <see cref="Synced"/> represent pending offline changes that must be
/// pushed to the API when connectivity is available.
/// </summary>
public enum SyncState
{
    /// <summary>The local row matches the server (no pending change).</summary>
    Synced = 0,

    /// <summary>The row was created offline and has not yet been posted to the server.</summary>
    PendingCreate = 1,

    /// <summary>The row was edited offline and the update has not yet reached the server.</summary>
    PendingUpdate = 2,

    /// <summary>The row was deleted offline and the deletion has not yet reached the server.</summary>
    PendingDelete = 3
}
