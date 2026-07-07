namespace VeneerApp.Api.Configuration;

/// <summary>
/// Helper used by options types to decide whether a configuration value is a real
/// credential or still the shipped placeholder (which contains the word REPLACE).
/// </summary>
public static class ConfigurationGuard
{
    /// <summary>
    /// Returns <c>true</c> when <paramref name="value"/> is non-empty and does not
    /// contain the <c>REPLACE</c> placeholder token used in the default appsettings.
    /// </summary>
    public static bool HasRealValue(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value.IndexOf("REPLACE", StringComparison.OrdinalIgnoreCase) < 0;
}
