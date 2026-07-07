namespace VeneerApp.Api.Configuration;

/// <summary>
/// Configuration for the Azure OpenAI resource used to interpret natural-language
/// (voice) commands. Bound from the <c>AzureOpenAI</c> section of configuration.
/// </summary>
public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";

    /// <summary>Endpoint of the Azure OpenAI resource, e.g. https://my-resource.openai.azure.com/.</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>API key for the Azure OpenAI resource.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Name of the deployed chat model (deployment name, not the base model id).</summary>
    public string ChatDeploymentName { get; set; } = string.Empty;

    /// <summary>
    /// <c>true</c> when every value is present and none still contains the placeholder
    /// token, indicating real credentials have been supplied.
    /// </summary>
    public bool IsConfigured =>
        ConfigurationGuard.HasRealValue(Endpoint) &&
        ConfigurationGuard.HasRealValue(ApiKey) &&
        ConfigurationGuard.HasRealValue(ChatDeploymentName);
}
