namespace VeneerApp.Mobile.Services;

/// <summary>
/// Authenticates users for the two supported sign-in paths and supports sign-out.
/// </summary>
public interface IAuthService
{
    /// <summary>Signs in as an administrator (Azure AD B2B when configured).</summary>
    Task<AuthResult> SignInAdminAsync(CancellationToken cancellationToken = default);

    /// <summary>Signs in as a customer (Azure AD B2C when configured).</summary>
    Task<AuthResult> SignInCustomerAsync(CancellationToken cancellationToken = default);

    /// <summary>Clears any cached account/token for the current user.</summary>
    Task SignOutAsync(CancellationToken cancellationToken = default);
}
