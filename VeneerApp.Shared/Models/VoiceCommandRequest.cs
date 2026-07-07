namespace VeneerApp.Shared.Models;

/// <summary>
/// A natural-language command (typically produced by speech-to-text) that the
/// API interprets with GenAI to either create a buy order or query existing ones.
/// </summary>
/// <param name="Text">The transcribed natural-language text, e.g.
/// "Add 200 cubic meters of high quality logs from Ram Timber at 450 rupees each".</param>
public record VoiceCommandRequest(string Text);
