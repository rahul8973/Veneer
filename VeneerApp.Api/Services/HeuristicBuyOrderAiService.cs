using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Services;

/// <summary>
/// Offline <see cref="IBuyOrderAiService"/> used when Azure OpenAI is not configured.
/// Uses regex/keyword heuristics so the voice add/query features remain usable without
/// any Azure subscription. Replaced automatically once real Azure OpenAI settings are supplied.
/// </summary>
public sealed class HeuristicBuyOrderAiService : IBuyOrderAiService
{
    public Task<BuyOrder> ParseBuyOrderAsync(string text, CancellationToken cancellationToken = default) =>
        Task.FromResult(BuyOrderTextParser.HeuristicParse(text));

    public Task<BuyOrderQueryIntent> InterpretQueryAsync(string text, CancellationToken cancellationToken = default) =>
        Task.FromResult(new BuyOrderQueryIntent(BuyOrderTextParser.ExtractSupplier(text)));
}
