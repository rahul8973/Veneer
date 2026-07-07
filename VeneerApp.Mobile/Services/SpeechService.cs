#if ANDROID
using Android.Content;
using Android.Speech;
using Application = Android.App.Application;
#endif

namespace VeneerApp.Mobile.Services;

/// <summary>
/// Speech-to-text using the platform's native recognizer. Currently implemented for
/// Android via the system speech dialog (<see cref="RecognizerIntent"/>); other platforms
/// return a graceful "not supported" result until a native implementation is added.
/// </summary>
public class SpeechService : ISpeechService
{
    public async Task<SpeechResult> ListenAsync(CancellationToken cancellationToken = default)
    {
#if ANDROID
        var status = await Permissions.RequestAsync<Permissions.Microphone>();
        if (status != PermissionStatus.Granted)
        {
            return SpeechResult.Failure("Microphone permission is required for voice input.");
        }

        if (!SpeechRecognizer.IsRecognitionAvailable(Application.Context))
        {
            return SpeechResult.Failure("Speech recognition is not available on this device.");
        }

        if (Platform.CurrentActivity is not MainActivity activity)
        {
            return SpeechResult.Failure("No active Android activity to host speech recognition.");
        }

        var completionSource = new TaskCompletionSource<string?>();
        MainActivity.SpeechResultCompletionSource = completionSource;

        try
        {
            using var intent = new Intent(RecognizerIntent.ActionRecognizeSpeech);
            intent.PutExtra(RecognizerIntent.ExtraLanguageModel, RecognizerIntent.LanguageModelFreeForm);
            intent.PutExtra(RecognizerIntent.ExtraPrompt, "Speak your buy order");
            activity.StartActivityForResult(intent, MainActivity.SpeechRequestCode);
        }
        catch (Exception ex)
        {
            MainActivity.SpeechResultCompletionSource = null;
            return SpeechResult.Failure($"Could not start speech recognition: {ex.Message}");
        }

        using (cancellationToken.Register(() => completionSource.TrySetResult(null)))
        {
            var text = await completionSource.Task;
            return string.IsNullOrWhiteSpace(text)
                ? SpeechResult.Failure("No speech was recognized. Please try again.")
                : SpeechResult.Success(text!);
        }
#else
        await Task.CompletedTask;
        return SpeechResult.Failure("Voice input is currently supported on Android only.");
#endif
    }
}
