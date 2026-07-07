using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// <see cref="HttpClient"/>-based implementation of <see cref="IBuyOrderApiClient"/>.
/// Uses string-based enum serialization to match the API contract.
/// </summary>
public class BuyOrderApiClient : IBuyOrderApiClient
{
    private const string BasePath = "buyorders";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;

    public BuyOrderApiClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IReadOnlyList<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _httpClient.GetFromJsonAsync<List<BuyOrder>>(BasePath, SerializerOptions, cancellationToken);
        return orders ?? [];
    }

    public async Task<IReadOnlyList<BuyOrder>> GetBySupplierAsync(string supplier, CancellationToken cancellationToken = default)
    {
        var url = $"{BasePath}?supplier={Uri.EscapeDataString(supplier)}";
        var orders = await _httpClient.GetFromJsonAsync<List<BuyOrder>>(url, SerializerOptions, cancellationToken);
        return orders ?? [];
    }

    public async Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"{BasePath}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BuyOrder>(SerializerOptions, cancellationToken);
    }

    public async Task<BuyOrder?> CreateAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(BasePath, order, SerializerOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BuyOrder>(SerializerOptions, cancellationToken);
    }

    public async Task<BuyOrder?> CreateFromVoiceAsync(string text, CancellationToken cancellationToken = default)
    {
        var request = new VoiceCommandRequest(text);
        using var response = await _httpClient.PostAsJsonAsync($"{BasePath}/voice", request, SerializerOptions, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<BuyOrder>(SerializerOptions, cancellationToken);
        }

        throw new InvalidOperationException(await ReadProblemMessageAsync(response, cancellationToken));
    }

    public async Task<BuyOrderQueryResponse?> QueryByVoiceAsync(string text, CancellationToken cancellationToken = default)
    {
        var request = new VoiceCommandRequest(text);
        using var response = await _httpClient.PostAsJsonAsync($"{BasePath}/query", request, SerializerOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BuyOrderQueryResponse>(SerializerOptions, cancellationToken);
    }

    public async Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync($"{BasePath}/{order.Id}", order, SerializerOptions, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"{BasePath}/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private static async Task<string> ReadProblemMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;

            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = new List<string>();
                foreach (var property in errors.EnumerateObject())
                {
                    foreach (var message in property.Value.EnumerateArray())
                    {
                        if (message.GetString() is { Length: > 0 } text)
                        {
                            messages.Add(text);
                        }
                    }
                }

                if (messages.Count > 0)
                {
                    return string.Join(" ", messages);
                }
            }

            if (root.TryGetProperty("title", out var title) && title.GetString() is { Length: > 0 } titleText)
            {
                return titleText;
            }
        }
        catch (JsonException)
        {
            // Body was not problem-details JSON; fall through to a generic message.
        }

        return $"The request failed with status {(int)response.StatusCode}.";
    }
}
