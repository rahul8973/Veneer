using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Azure.Cosmos;
using VeneerApp.Api.Configuration;
using VeneerApp.Shared.Models;

namespace VeneerApp.Api.Data;

/// <summary>
/// Azure Cosmos DB-backed <see cref="IBuyOrderStore"/>. <see cref="BuyOrder"/> is stored
/// directly: System.Text.Json camelCase serialization maps <see cref="BuyOrder.Id"/> to the
/// Cosmos <c>id</c> and <see cref="BuyOrder.SupplierName"/> to the <c>/supplierName</c>
/// partition key.
/// </summary>
public sealed class CosmosBuyOrderStore : IBuyOrderStore
{
    private const string PartitionKeyPath = "/supplierName";

    private readonly Container _container;

    private CosmosBuyOrderStore(Container container) => _container = container;

    /// <summary>
    /// Creates the client, ensures the database and container exist, and returns a ready store.
    /// </summary>
    public static async Task<CosmosBuyOrderStore> CreateAsync(CosmosDbOptions options, CancellationToken cancellationToken = default)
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
            new ContainerProperties(options.ContainerName, PartitionKeyPath),
            cancellationToken: cancellationToken);

        return new CosmosBuyOrderStore(container.Container);
    }

    public Task<IReadOnlyCollection<BuyOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        QueryAsync(new QueryDefinition("SELECT * FROM c"), cancellationToken);

    public Task<IReadOnlyCollection<BuyOrder>> GetBySupplierAsync(string supplierName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(supplierName))
        {
            return GetAllAsync(cancellationToken);
        }

        var query = new QueryDefinition("SELECT * FROM c WHERE CONTAINS(c.supplierName, @supplier, true)")
            .WithParameter("@supplier", supplierName);

        return QueryAsync(query, cancellationToken);
    }

    public async Task<BuyOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
            .WithParameter("@id", id.ToString());

        var matches = await QueryAsync(query, cancellationToken);
        return matches.FirstOrDefault();
    }

    public async Task<BuyOrder> AddAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        if (order.Id == Guid.Empty)
        {
            order.Id = Guid.NewGuid();
        }

        await _container.UpsertItemAsync(order, new PartitionKey(order.SupplierName), cancellationToken: cancellationToken);
        return order;
    }

    public async Task<bool> UpdateAsync(BuyOrder order, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(order.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        // The supplier (partition key) may have changed; remove the old document first.
        if (!string.Equals(existing.SupplierName, order.SupplierName, StringComparison.Ordinal))
        {
            await _container.DeleteItemAsync<BuyOrder>(order.Id.ToString(), new PartitionKey(existing.SupplierName), cancellationToken: cancellationToken);
        }

        await _container.UpsertItemAsync(order, new PartitionKey(order.SupplierName), cancellationToken: cancellationToken);
        return true;
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await _container.DeleteItemAsync<BuyOrder>(id.ToString(), new PartitionKey(existing.SupplierName), cancellationToken: cancellationToken);
        return true;
    }

    private async Task<IReadOnlyCollection<BuyOrder>> QueryAsync(QueryDefinition query, CancellationToken cancellationToken)
    {
        var results = new List<BuyOrder>();
        using var iterator = _container.GetItemQueryIterator<BuyOrder>(query);

        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(cancellationToken);
            results.AddRange(page);
        }

        return results;
    }
}
