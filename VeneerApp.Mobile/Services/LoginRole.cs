namespace VeneerApp.Mobile.Services;

/// <summary>
/// Identifies which sign-in experience a user chose. Admins authenticate through
/// Azure AD B2B; customers authenticate through Azure AD B2C.
/// </summary>
public enum LoginRole
{
    Admin,
    Customer
}
