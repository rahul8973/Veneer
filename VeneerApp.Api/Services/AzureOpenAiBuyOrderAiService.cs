using System.ClientModel;
using System.Text.Json;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using VeneerApp.Api.Configuration;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Services;

/// <summary>
/// <see cref="IBuyOrderAiService"/> backed by Azure OpenAI. Uses JSON-mode chat
/// completions to turn natural-language (voice) text into a structured buy order or a
/// query intent. Falls back to the heuristic parser if a call fails, so a transient
/// outage never breaks the feature.
/// </summary>
public sealed class AzureOpenAiBuyOrderAiService : IBuyOrderAiService
{
    private const string ParseSystemPrompt =
        "You convert a wood-log purchase instruction into JSON for a veneer business. " +
        "Return ONLY a JSON object with these keys: " +
        "supplierName (string), quality (one of High, Medium, Low), quantity (number), " +
        "unit (one of CubicMeter, Kg), unitPrice (number), currency (one of NPR, INR), " +
        "orderDate (YYYY-MM-DD or null), notes (string or null). " +
        "Infer sensible values. If a field is missing use defaults: quality High, unit CubicMeter, currency NPR. " +
        "Do not include any commentary or text outside the JSON object.";

    private const string QuerySystemPrompt =
        "Extract the supplier/seller name the user wants to filter wood-log buy orders by. " +
        "Return ONLY a JSON object of the form {\"supplierName\": string|null}. " +
        "Use null when the user asks for all orders or when no supplier is mentioned.";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ChatClient _chatClient;
    private readonly ILogger<AzureOpenAiBuyOrderAiService> _logger;

    public AzureOpenAiBuyOrderAiService(AzureOpenAIOptions options, ILogger<AzureOpenAiBuyOrderAiService> logger)
    {
        var azureClient = new AzureOpenAIClient(new Uri(options.Endpoint), new ApiKeyCredential(options.ApiKey));
        _chatClient = azureClient.GetChatClient(options.ChatDeploymentName);
        _logger = logger;
    }

    public async Task<BuyOrder> ParseBuyOrderAsync(string text, CancellationToken cancellationToken = default)
    {
        var json = await CompleteJsonAsync(ParseSystemPrompt, text, cancellationToken);
        if (json is not null)
        {
            try
            {
                var ai = JsonSerializer.Deserialize<AiBuyOrder>(json, JsonOptions);
                if (ai is not null)
                {
                    return Map(ai, text);
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Azure OpenAI returned unparseable buy-order JSON; falling back to heuristics.");
            }
        }

        return BuyOrderTextParser.HeuristicParse(text);
    }

    public async Task<BuyOrderQueryIntent> InterpretQueryAsync(string text, CancellationToken cancellationToken = default)
    {
        var json = await CompleteJsonAsync(QuerySystemPrompt, text, cancellationToken);
        if (json is not null)
        {
            try
            {
                var ai = JsonSerializer.Deserialize<AiQuery>(json, JsonOptions);
                var supplier = string.IsNullOrWhiteSpace(ai?.SupplierName) ? null : ai!.SupplierName!.Trim();
                return new BuyOrderQueryIntent(supplier);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Azure OpenAI returned unparseable query JSON; falling back to heuristics.");
            }
        }

        return new BuyOrderQueryIntent(BuyOrderTextParser.ExtractSupplier(text));
    }

    private async Task<string?> CompleteJsonAsync(string systemPrompt, string userText, CancellationToken cancellationToken)
    {
        var messages = new ChatMessage[]
        {
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(userText)
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
        };

        try
        {
            ClientResult<ChatCompletion> result = await _chatClient.CompleteChatAsync(messages, options, cancellationToken);
            return result.Value.Content.Count > 0 ? result.Value.Content[0].Text : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Azure OpenAI chat completion failed; falling back to heuristics.");
            return null;
        }
    }

    private static BuyOrder Map(AiBuyOrder ai, string originalText)
    {
        var supplier = string.IsNullOrWhiteSpace(ai.SupplierName)
            ? BuyOrderTextParser.ExtractSupplier(originalText) ?? string.Empty
            : ai.SupplierName.Trim();

        return new BuyOrder
        {
            SupplierName = supplier,
            Quality = BuyOrderTextParser.ParseQuality(ai.Quality),
            Quantity = ai.Quantity ?? 0m,
            Unit = BuyOrderTextParser.ParseUnit(ai.Unit),
            UnitPrice = ai.UnitPrice ?? 0m,
            Currency = BuyOrderTextParser.ParseCurrency(ai.Currency),
            OrderDate = DateOnly.TryParse(ai.OrderDate, out var date) ? date : DateOnly.FromDateTime(DateTime.Today),
            Notes = string.IsNullOrWhiteSpace(ai.Notes) ? null : ai.Notes.Trim()
        };
    }

    private sealed class AiBuyOrder
    {
        public string? SupplierName { get; set; }
        public string? Quality { get; set; }
        public decimal? Quantity { get; set; }
        public string? Unit { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Currency { get; set; }
        public string? OrderDate { get; set; }
        public string? Notes { get; set; }
    }

    private sealed class AiQuery
    {
        public string? SupplierName { get; set; }
    }
}
