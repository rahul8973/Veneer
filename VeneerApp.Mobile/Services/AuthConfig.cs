namespace VeneerApp.Mobile.Services;

/// <summary>
/// Settings for one Azure AD sign-in authority (either B2B for admins or B2C for customers).
/// </summary>
public sealed class AuthAuthorityConfig
{
    public string ClientId { get; init; } = string.Empty;

    public string Authority { get; init; } = string.Empty;

    public string RedirectUri { get; init; } = string.Empty;

    /// <summary>
    /// <c>true</c> when the values are present and contain no placeholder token,
    /// indicating real Azure AD details have been supplied.
    /// </summary>
    public bool IsConfigured =>
        AuthConfig.HasRealValue(ClientId) &&
        AuthConfig.HasRealValue(Authority);
}

/// <summary>
/// Holds Azure AD B2B (Admin) and B2C (Customer) settings. The shipped values contain the
/// <c>REPLACE</c> token, so <see cref="AuthAuthorityConfig.IsConfigured"/> is <c>false</c> and
/// the app uses a mock sign-in. Supply real values to activate MSAL automatically — this mirrors
/// the dummy-config pattern used by the API for Azure OpenAI and Cosmos DB.
/// </summary>
public static class AuthConfig
{
    /// <summary>Default scopes requested for the API.</summary>
    public static readonly string[] Scopes = ["openid", "profile"];

    /// <summary>Azure AD B2B settings used for the Admin sign-in path.</summary>
    public static AuthAuthorityConfig Admin { get; } = new()
    {
        ClientId = "076a6268-77a2-47b4-86c9-1779348301dc",
        Authority = "https://login.microsoftonline.com/c71b6e03-4bca-4488-9b16-11df0e9bf311",
        RedirectUri = "msauth://com.companyname.veneerapp.mobile/RO58WGPoYZXv094YdzWHFBFboC4%3D"
    };

    /// <summary>Azure AD B2C settings used for the Customer sign-in path.</summary>
    public static AuthAuthorityConfig Customer { get; } = new()
    {
        ClientId = "REPLACE_WITH_CUSTOMER_B2C_CLIENT_ID",
        Authority = "https://REPLACE_WITH_TENANT.b2clogin.com/REPLACE_WITH_TENANT.onmicrosoft.com/B2C_1_signupsignin",
        RedirectUri = "msauth://com.companyname.veneerapp.mobile/REPLACE_WITH_SIGNATURE_HASH"
    };

    /// <summary>
    /// Returns <c>true</c> when a value is present and does not contain the placeholder
    /// token <c>REPLACE</c>.
    /// </summary>
    public static bool HasRealValue(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        !value.Contains("REPLACE", StringComparison.OrdinalIgnoreCase);
}
