namespace VeneerApp.Mobile.Services;

/// <summary>Details of the currently signed-in user.</summary>
/// <param name="DisplayName">Friendly name shown in the UI.</param>
/// <param name="Role">Whether the user signed in as an admin or a customer.</param>
/// <param name="AccessToken">Bearer token for API calls, when available.</param>
public sealed record UserSession(string DisplayName, LoginRole Role, string? AccessToken)
{
    /// <summary>Human-readable role label for display.</summary>
    public string RoleLabel => Role == LoginRole.Admin ? "Admin" : "Customer";
}

/// <summary>Outcome of a sign-in attempt.</summary>
/// <param name="IsSuccess">Whether authentication succeeded.</param>
/// <param name="Session">The created session when successful; otherwise <c>null</c>.</param>
/// <param name="ErrorMessage">A user-facing reason when not successful; otherwise <c>null</c>.</param>
public sealed record AuthResult(bool IsSuccess, UserSession? Session, string? ErrorMessage)
{
    public static AuthResult Success(UserSession session) => new(true, session, null);

    public static AuthResult Failure(string errorMessage) => new(false, null, errorMessage);
}
