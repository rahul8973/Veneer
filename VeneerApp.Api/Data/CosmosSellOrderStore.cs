using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Azure.Cosmos;
using VeneerApp.Api.Configuration;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Azure Cosmos DB-backed <see cref="ISellOrderStore"/>. <see cref="SellOrder"/> is stored
/// directly: System.Text.Json camelCase serialization maps <see cref="SellOrder.Id"/> to the
/// Cosmos <c>id</c> and <see cref="SellOrder.CustomerName"/> to the <c>/customerName</c>
/// partition key.
/// </summary>
public sealed class CosmosSellOrderStore : ISellOrderStore
{
    private const string PartitionKeyPath = "/customerName";

    private readonly Container _container;

    private CosmosSellOrderStore(Container container) => _container = container;

    /// <summary>
    /// Creates the client, ensures the database and container exist, and returns a ready store.
    /// </summary>
    public static async Task<CosmosSellOrderStore> CreateAsync(CosmosDbOptions options, CancellationToken cancellationToken = default)
    {
        var serializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        var clientOptions = new CosmosClientOptions
        {
            Serializer = new SystemTextJsonCosmosSerializer(serializerOptions)
        };

        var client = new CosmosClient(options.AccountEndpoint, options.AccountKey, clientOptions);

        var database = await client.CreateDatabaseIfNotExistsAsync(options.DatabaseName, cancellationToken: cancellationToken);
        var container = await database.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties(options.SellContainerName, PartitionKeyPath),
            cancellationToken: cancellationToken);

        return new CosmosSellOrderStore(container.Container);
    }

    public Task<IReadOnlyCollection<SellOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        QueryAsync(new QueryDefinition("SELECT * FROM c"), cancellationToken);

    public Task<IReadOnlyCollection<SellOrder>> GetByCustomerAsync(string customerName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            return GetAllAsync(cancellationToken);
        }

        var query = new QueryDefinition("SELECT * FROM c WHERE CONTAINS(c.customerName, @customer, true)")
            .WithParameter("@customer", customerName);

        return QueryAsync(query, cancellationToken);
    }

    public async Task<SellOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
            .WithParameter("@id", id.ToString());

        var matches = await QueryAsync(query, cancellationToken);
        return matches.FirstOrDefault();
    }

    public async Task<SellOrder> AddAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        if (order.Id == Guid.Empty)
        {
            order.Id = Guid.NewGuid();
        }

        await _container.UpsertItemAsync(order, new PartitionKey(order.CustomerName), cancellationToken: cancellationToken);
        return order;
    }

    public async Task<bool> UpdateAsync(SellOrder order, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(order.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        // The customer (partition key) may have changed; remove the old document first.
        if (!string.Equals(existing.CustomerName, order.CustomerName, StringComparison.Ordinal))
        {
            await _container.DeleteItemAsync<SellOrder>(order.Id.ToString(), new PartitionKey(existing.CustomerName), cancellationToken: cancellationToken);
        }

        await _container.UpsertItemAsync(order, new PartitionKey(order.CustomerName), cancellationToken: cancellationToken);
        return true;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await _container.DeleteItemAsync<SellOrder>(id.ToString(), new PartitionKey(existing.CustomerName), cancellationToken: cancellationToken);
        return true;
    }

    private async Task<IReadOnlyCollection<SellOrder>> QueryAsync(QueryDefinition query, CancellationToken cancellationToken)
    {
        var results = new List<SellOrder>();
        using var iterator = _container.GetItemQueryIterator<SellOrder>(query);

        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(page);
        }

        return results;
    }
}
