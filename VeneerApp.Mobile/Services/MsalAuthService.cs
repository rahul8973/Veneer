using Microsoft.Identity.Client;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// MSAL-backed <see cref="IAuthService"/>. Admins sign in through Azure AD B2B and
/// customers through Azure AD B2C, each using its own <see cref="IPublicClientApplication"/>.
/// This implementation is only registered when <see cref="AuthConfig"/> contains real
/// values; otherwise <see cref="MockAuthService"/> is used.
/// </summary>
public class MsalAuthService : IAuthService
{
    private readonly Lazy<IPublicClientApplication?> _adminClient;
    private readonly Lazy<IPublicClientApplication?> _customerClient;

    public MsalAuthService()
    {
        _adminClient = new Lazy<IPublicClientApplication?>(() => Build(AuthConfig.Admin));
        _customerClient = new Lazy<IPublicClientApplication?>(() => Build(AuthConfig.Customer));
    }

    public Task<AuthResult> SignInAdminAsync(CancellationToken cancellationToken = default) =>
        SignInAsync(_adminClient.Value, LoginRole.Admin, "Azure AD B2B (Admin)", cancellationToken);

    public Task<AuthResult> SignInCustomerAsync(CancellationToken cancellationToken = default) =>
        SignInAsync(_customerClient.Value, LoginRole.Customer, "Azure AD B2C (Customer)", cancellationToken);

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        await RemoveAccountsAsync(_adminClient.Value);
        await RemoveAccountsAsync(_customerClient.Value);
    }

    private static async Task<AuthResult> SignInAsync(
        IPublicClientApplication? client,
        LoginRole role,
        string pathLabel,
        CancellationToken cancellationToken)
    {
        if (client is null)
        {
            return AuthResult.Failure($"{pathLabel} sign-in is not configured. Add the Azure AD details in AuthConfig.");
        }

        try
        {
            AuthenticationResult result;
            var accounts = await client.GetAccountsAsync();
            var existing = accounts.FirstOrDefault();

            if (existing is not null)
            {
                result = await client.AcquireTokenSilent(AuthConfig.Scopes, existing)
                    .ExecuteAsync(cancellationToken);
            }
            else
            {
                var builder = client.AcquireTokenInteractive(AuthConfig.Scopes);

#if ANDROID
                if (Platform.CurrentActivity is { } activity)
                {
                    builder = builder.WithParentActivityOrWindow(activity);
                }
#endif

                result = await builder.ExecuteAsync(cancellationToken);
            }

            var displayName = result.Account?.Username ?? $"{role} user";
            return AuthResult.Success(new UserSession(displayName, role, result.AccessToken));
        }
        catch (MsalClientException ex) when (ex.ErrorCode == MsalError.AuthenticationCanceledError)
        {
            return AuthResult.Failure("Sign-in was cancelled.");
        }
        catch (MsalException ex)
        {
            return AuthResult.Failure($"{pathLabel} sign-in failed: {ex.Message}");
        }
    }

    private static async Task RemoveAccountsAsync(IPublicClientApplication? client)
    {
        if (client is null)
        {
            return;
        }

        var accounts = await client.GetAccountsAsync();
        foreach (var account in accounts)
        {
            await client.RemoveAsync(account);
        }
    }

    private static IPublicClientApplication? Build(AuthAuthorityConfig config)
    {
        if (!config.IsConfigured)
        {
            return null;
        }

        var builder = PublicClientApplicationBuilder
            .Create(config.ClientId)
            .WithAuthority(config.Authority);

        if (AuthConfig.HasRealValue(config.RedirectUri))
        {
            builder = builder.WithRedirectUri(config.RedirectUri);
        }

        return builder.Build();
    }
}
