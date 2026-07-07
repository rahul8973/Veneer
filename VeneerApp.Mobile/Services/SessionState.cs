namespace VeneerApp.Mobile.Services;

/// <summary>
/// Holds the currently signed-in user for the lifetime of the app session so pages,
/// the shell flyout, and sign-out logic can react to authentication state.
/// </summary>
public sealed class SessionState
{
    /// <summary>The current user, or <c>null</c> when no one is signed in.</summary>
    public UserSession? CurrentUser { get; private set; }

    /// <summary>Raised whenever <see cref="CurrentUser"/> changes.</summary>
    public event EventHandler? Changed;

    public bool IsAuthenticated => CurrentUser is not null;

    public void SignIn(UserSession session)
    {
        CurrentUser = session;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SignOut()
    {
        CurrentUser = null;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
