using System.Text.Json;
using Microsoft.Azure.Cosmos;

namespace VeneerApp.Api.Data;

/// <summary>
/// A <see cref="CosmosSerializer"/> backed by System.Text.Json so Cosmos uses the same
/// serialization rules as the rest of the app (camelCase, native <see cref="DateOnly"/>
/// support, string enums). This is what maps <c>BuyOrder.Id</c> to the Cosmos <c>id</c>
/// and <c>SupplierName</c> to the <c>/supplierName</c> partition key.
/// </summary>
internal sealed class SystemTextJsonCosmosSerializer : CosmosSerializer
{
    private readonly JsonSerializerOptions _options;

    public SystemTextJsonCosmosSerializer(JsonSerializerOptions options) => _options = options;

    public override T FromStream<T>(Stream stream)
    {
        using (stream)
        {
            if (stream.CanSeek && stream.Length == 0)
            {
                return default!;
            }

            if (typeof(Stream).IsAssignableFrom(typeof(T)))
            {
                return (T)(object)stream;
            }

            return JsonSerializer.Deserialize<T>(stream, _options)!;
        }
    }

    public override Stream ToStream<T>(T input)
    {
        var stream = new MemoryStream();
        JsonSerializer.Serialize(stream, input, _options);
        stream.Position = 0;
        return stream;
    }
}
