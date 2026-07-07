using Microsoft.Maui.Devices;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Resolves the base address of the VeneerApp API. Targets the API deployed to Azure App
/// Service over HTTPS. For inner-loop debugging against a locally running API, set
/// <see cref="UseLocalApi"/> to <c>true</c> (Android emulators reach the host loopback via
/// 10.0.2.2; other targets use localhost).
/// </summary>
/// <remarks>
/// The trailing slash on every address is required: the API clients issue relative requests
/// (e.g. "buyorders", "sellorders"), and <see cref="System.Net.Http.HttpClient"/> only appends
/// them correctly when the base address ends in '/'.
/// </remarks>
public static class ApiConfig
{
    /// <summary>The deployed API endpoint (Azure App Service).</summary>
    private const string AzureBaseAddress = "https://avyuktaihub.azurewebsites.net/";

    /// <summary>Set to <c>true</c> to target a locally running API instead of Azure.</summary>
    private const bool UseLocalApi = false;

    public static string BaseAddress => UseLocalApi
        ? (DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5016/"
            : "http://localhost:5016/")
        : AzureBaseAddress;

    /// <summary>
    /// Creates an <see cref="HttpClient"/> pointed at <see cref="BaseAddress"/> with a timeout
    /// generous enough to absorb Azure App Service cold starts (the first request after the app
    /// has been idle can take several seconds to spin the worker back up).
    /// </summary>
    public static HttpClient CreateClient() => new()
    {
        BaseAddress = new Uri(BaseAddress),
        Timeout = TimeSpan.FromSeconds(100)
    };
}
