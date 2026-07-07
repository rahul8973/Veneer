namespace VeneerApp.Mobile.Services;

/// <summary>
/// Offline sign-in used until real Azure AD B2B/B2C details are supplied in
/// <see cref="AuthConfig"/>. It performs no real authentication and simply returns a
/// session for the chosen role so the rest of the app can be developed and demoed.
/// </summary>
public class MockAuthService : IAuthService
{
    public Task<AuthResult> SignInAdminAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(AuthResult.Success(new UserSession("Admin (demo)", LoginRole.Admin, AccessToken: null)));

    public Task<AuthResult> SignInCustomerAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(AuthResult.Success(new UserSession("Customer (demo)", LoginRole.Customer, AccessToken: null)));

    public Task SignOutAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
