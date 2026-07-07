namespace VeneerApp.Mobile.Services;

/// <summary>
/// Outcome of a synchronization pass: how many local changes were pushed, how many server
/// records were pulled, and how many operations failed (left pending for a later retry).
/// </summary>
public readonly record struct SyncResult(int Pushed, int Pulled, int Failed, bool WasOnline)
{
    /// <summary>A skipped sync because the device was offline.</summary>
    public static SyncResult Offline => new(0, 0, 0, false);

    public bool HasChanges => Pushed > 0 || Pulled > 0;
}
