using System;
using Linde.LiMA_NG.Common;
using Android.Net.Wifi;
using System.Net.Sockets;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Alerts;
using Android.Widget;

#if ANDROID
using Android.Content;
using Android.Net;
using Android.OS;
#endif

namespace Linde.LIMA_NG.MAUI.Core.Network;

public static class NetworkManager
{
    /// <summary>
    /// Checks if the device is connected to the internet by verifying the network access status.
    /// </summary>
    public static bool IsConnected
    {
        get
        {
            var networkAccess = Connectivity.Current.NetworkAccess;
            bool isConstrainedInternet = networkAccess == NetworkAccess.ConstrainedInternet;
            bool isInternet = networkAccess == NetworkAccess.Internet;
            bool result = networkAccess != NetworkAccess.ConstrainedInternet && networkAccess == NetworkAccess.Internet;
            NGLog.Logger().Information($"NetworkManager.IsConnected - ConstrainedInternet: {isConstrainedInternet}, Internet: {isInternet}, Result: {result}");
            return result;
        }
    }
    /// <summary>
    /// Asynchronously checks if the device has a validated internet connection by attempting to connect to a well-known external server (Google DNS).
    /// If the device is connected to a network but cannot reach the external server, it logs an error and displays a toast message indicating that there is no internet access.    
    /// </summary>
    /// <returns></returns>
    public static async Task<bool> IsInternetValidatedAsync()
    {
        if (IsConnected)
        {
            try
            {
                using var client = new TcpClient();

                // Create a cancellation token that automatically fires after 2 seconds
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));

                // Pass the token directly into the ConnectAsync method
                await client.ConnectAsync("8.8.8.8", 53, cts.Token);

                return await Task.FromResult(client.Connected);
            }
            catch (SocketException)
            {
                NGLog.Logger().Error("NetworkManager.IsInternetValidatedAsync() - Wifi/Cellular Connected but No Internet.");
                await Toast.Make("Wifi/Cellular Connected but No Internet.", ToastDuration.Long, 14).Show();
                return await Task.FromResult(false);
            }
        }
        else
        {
            return await Task.FromResult(false);
        }
    }
    /// <summary>
    /// Asynchronously retrieves WiFi information for devices running Android versions below API level 31 (Android 12). It uses the WifiManager to get the current WiFi connection details, such as SSID, BSSID, RSSI, Link Speed, Frequency, and IP Address. If the device is not connected to WiFi or if the context is null, it logs appropriate warnings or errors.
    /// </summary>
    /// <returns></returns>
    public static async Task GetWifiInfoLegacy()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(31))
        {
#if ANDROID
            var context = Platform.AppContext;
            if (context != null)
            {
                var wifiManager = context.GetSystemService(Context.WifiService) as WifiManager;
                var wifi = wifiManager?.ConnectionInfo;
                if (wifi != null && wifi.SupplicantState == SupplicantState.Completed)
                {
                    NGLog.Logger().Information($"NetworkManager.GetWifiInfoLegacy() - SSID: {wifi.SSID}, BSSID: {wifi.BSSID}, RSSI: {wifi.Rssi}, LinkSpeed: {wifi.LinkSpeed}, Frequency: {wifi.Frequency}, IpAddress: {wifi.IpAddress}");
                }
                else
                {
                    NGLog.Logger().Warning("NetworkManager.GetWifiInfoLegacy() - No Wi-Fi connection info available.");
                }
            }
            else
            {
                NGLog.Logger().Error("NetworkManager.GetWifiInfoLegacy() - Platform.AppContext is null.");
            }
#endif
        }
    }
    /// <summary>
    /// Asynchronously retrieves WiFi information for devices running Android API level 31 (Android 12) and above. It uses the ConnectivityManager to get the current network capabilities and link properties, including SSID, BSSID, RSSI, Link Speed, Frequency, IPv4 and IPv6 addresses, Gateway, and DHCP Server. It also checks if the connection is not a VPN. If the device is not connected to WiFi or if the context is null, it logs appropriate warnings or errors.
    /// </summary>
    /// <returns></returns>
    public static async Task GetWifiInfoApi31Async()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(31))
        {
#if ANDROID
            var context = Platform.AppContext;
            if (context != null)
            {
                var connectivityManager = context.GetSystemService(Context.ConnectivityService) as ConnectivityManager;
                var network = connectivityManager?.ActiveNetwork;
                var capabilities = connectivityManager?.GetNetworkCapabilities(network);
                if (capabilities != null)
                {
                    bool isNotVpn = capabilities.HasCapability(NetCapability.NotVpn);
                    NGLog.Logger().Information($"NetworkManager.Connectivity_ConnectivityChanged() - IsNotVpn: {isNotVpn}");
                }
                var link = connectivityManager?.GetLinkProperties(network);
                if (capabilities?.TransportInfo is WifiInfo wifi)
                {
                    NGLog.Logger().Information($"NetworkManager.GetWifiInfoApi31Async() - SSID: {wifi.SSID}{wifi.HiddenSSID}, BSSID: {wifi.BSSID}, RSSI: {wifi.Rssi}, LinkSpeed: {wifi.LinkSpeed}, Frequency: {wifi.Frequency}, Ipv4Address: {link?.LinkAddresses
                        .FirstOrDefault(x => x.Address is Java.Net.Inet4Address)?
                        .Address?.HostAddress}, Ipv6Address:{link?.LinkAddresses
                        .FirstOrDefault(x => x.Address is Java.Net.Inet6Address)?
                        .Address?.HostAddress}, Gateway:{link?.Routes
                        .FirstOrDefault(x => x.IsDefaultRoute)?
                        .Gateway?.HostAddress}, DhcpServer: {link?.DhcpServerAddress?.HostAddress}");
                }
                else
                {
                    NGLog.Logger().Warning("NetworkManager.GetWifiInfoApi31Async() - No Wi-Fi connection info available.");
                }
            }
            else
            {
                NGLog.Logger().Error("NetworkManager.GetWifiInfoApi31Async() - Platform.AppContext is null.");
            }
#endif
        }
    }
}

