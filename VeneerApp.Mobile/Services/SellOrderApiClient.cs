using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VeneerApp.Shared.Models;

namespace VeneerApp.Mobile.Services;

/// <summary>
/// <see cref="HttpClient"/>-based implementation of <see cref="ISellOrderApiClient"/>.
/// Uses string-based enum serialization to match the API contract.
/// </summary>
public class SellOrderApiClient : ISellOrderApiClient
{
    private const string BasePath = "sellorders";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;

    public SellOrderApiClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IReadOnlyList<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _httpClient.GetFromJsonAsync<List<SellOrder>>(BasePath, SerializerOptions, cancellationToken);
        return orders ?? [];
    }

    public async Task<IReadOnlyList<SellOrder>> GetByCustomerAsync(string customer, CancellationToken cancellationToken = default)
    {
        var url = $"{BasePath}?customer={Uri.EscapeDataString(customer)}";
        var orders = await _httpClient.GetFromJsonAsync<List<SellOrder>>(url, SerializerOptions, cancellationToken);
        return orders ?? [];
    }

    public async Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"{BasePath}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SellOrder>(SerializerOptions, cancellationToken);
    }

    public async Task<SellOrder?> CreateAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(BasePath, order, SerializerOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SellOrder>(SerializerOptions, cancellationToken);
    }

    public async Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync($"{BasePath}/{order.Id}", order, SerializerOptions, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"{BasePath}/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
