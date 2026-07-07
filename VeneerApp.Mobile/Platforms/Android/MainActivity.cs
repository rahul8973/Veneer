using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Speech;
using Microsoft.Identity.Client;

namespace VeneerApp.Mobile;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    /// <summary>Request code used for the system speech-recognition activity.</summary>
    public const int SpeechRequestCode = 9001;

    /// <summary>Completed by <see cref="OnActivityResult"/> with the recognized text (or null).</summary>
    public static TaskCompletionSource<string?>? SpeechResultCompletionSource;

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);

        // Return control to MSAL so interactive Microsoft Entra ID sign-in can complete.
        AuthenticationContinuationHelper.SetAuthenticationContinuationEventArgs(requestCode, resultCode, data);

        if (requestCode != SpeechRequestCode)
        {
            return;
        }

        var completionSource = SpeechResultCompletionSource;
        SpeechResultCompletionSource = null;

        if (resultCode == Result.Ok && data is not null)
        {
            var matches = data.GetStringArrayListExtra(RecognizerIntent.ExtraResults);
            completionSource?.TrySetResult(matches is { Count: > 0 } ? matches[0] : null);
        }
        else
        {
            completionSource?.TrySetResult(null);
        }
    }
}
