namespace VeneerApp.Mobile.Services;

/// <summary>Outcome of a speech-to-text capture.</summary>
/// <param name="IsSuccess">Whether speech was successfully recognized.</param>
/// <param name="Text">The recognized text when successful; otherwise <c>null</c>.</param>
/// <param name="ErrorMessage">A user-facing reason when not successful; otherwise <c>null</c>.</param>
public sealed record SpeechResult(bool IsSuccess, string? Text, string? ErrorMessage)
{
    public static SpeechResult Success(string text) => new(true, text, null);

    public static SpeechResult Failure(string errorMessage) => new(false, null, errorMessage);
}

/// <summary>
/// Captures a single spoken phrase and converts it to text using on-device speech
/// recognition.
/// </summary>
public interface ISpeechService
{
    Task<SpeechResult> ListenAsync(CancellationToken cancellationToken = default);
}
