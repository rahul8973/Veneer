namespace VeneerApp.Api.Configuration;

/// <summary>
/// Configuration for the Azure Cosmos DB account that persists buy orders.
/// Bound from the <c>CosmosDb</c> section of configuration.
/// </summary>
public class CosmosDbOptions
{
    public const string SectionName = "CosmosDb";

    /// <summary>Account endpoint, e.g. https://my-account.documents.azure.com:443/.</summary>
    public string AccountEndpoint { get; set; } = string.Empty;

    /// <summary>Primary or secondary account key.</summary>
    public string AccountKey { get; set; } = string.Empty;

    /// <summary>Database (created automatically on startup when configured).</summary>
    public string DatabaseName { get; set; } = "VeneerApp";

    /// <summary>Container that stores buy-order documents.</summary>
    public string ContainerName { get; set; } = "BuyOrders";

    /// <summary>Container that stores sell-order documents.</summary>
    public string SellContainerName { get; set; } = "SellOrders";

    /// <summary>
    /// <c>true</c> when the endpoint and key are present and contain no placeholder
    /// token, indicating a real Cosmos DB account has been supplied.
    /// </summary>
    public bool IsConfigured =>
        ConfigurationGuard.HasRealValue(AccountEndpoint) &&
        ConfigurationGuard.HasRealValue(AccountKey) &&
        !string.IsNullOrWhiteSpace(DatabaseName) &&
        !string.IsNullOrWhiteSpace(ContainerName);
}
