using System.Text.Json.Serialization;
using VeneerApp.Api.Configuration;
using VeneerApp.Api.Data;
using VeneerApp.Api.Endpoints;
using VeneerApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Bind Azure options. With the shipped dummy values (which contain the REPLACE token),
// IsConfigured is false and the app uses local fallbacks so it runs without a subscription.
var cosmosOptions = builder.Configuration.GetSection(CosmosDbOptions.SectionName).Get<CosmosDbOptions>() ?? new CosmosDbOptions();
var azureOpenAiOptions = builder.Configuration.GetSection(AzureOpenAIOptions.SectionName).Get<AzureOpenAIOptions>() ?? new AzureOpenAIOptions();
builder.Services.AddSingleton(cosmosOptions);
builder.Services.AddSingleton(azureOpenAiOptions);

// Persistence: Azure Cosmos DB when configured, otherwise an in-memory store.
if (cosmosOptions.IsConfigured)
{
    builder.Services.AddSingleton<IBuyOrderStore>(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<Program>>();
        try
        {
            return CosmosBuyOrderStore.CreateAsync(cosmosOptions).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to initialize Azure Cosmos DB. Falling back to the in-memory store.");
            return new InMemoryBuyOrderStore();
        }
    });

    builder.Services.AddSingleton<ISellOrderStore>(sp =>
    {
        var logger = sp.GetRequiredService<ILogger<Program>>();
        try
        {
            return CosmosSellOrderStore.CreateAsync(cosmosOptions).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to initialize Azure Cosmos DB sell store. Falling back to the in-memory store.");
            return new InMemorySellOrderStore();
        }
    });
}
else
{
    builder.Services.AddSingleton<IBuyOrderStore, InMemoryBuyOrderStore>();
    builder.Services.AddSingleton<ISellOrderStore, InMemorySellOrderStore>();
}

// GenAI: Azure OpenAI when configured, otherwise an offline heuristic parser.
if (azureOpenAiOptions.IsConfigured)
{
    builder.Services.AddSingleton<IBuyOrderAiService, AzureOpenAiBuyOrderAiService>();
}
else
{
    builder.Services.AddSingleton<IBuyOrderAiService, HeuristicBuyOrderAiService>();
}

var app = builder.Build();

// Surface which mode each subsystem is running in so the startup logs make the
// dummy-vs-real configuration obvious.
var startupLogger = app.Services.GetRequiredService<ILogger<Program>>();
startupLogger.LogInformation(
    "Buy-order persistence: {Store}",
    cosmosOptions.IsConfigured ? "Azure Cosmos DB" : "In-memory (no Cosmos DB configured - data is not persisted)");
startupLogger.LogInformation(
    "GenAI service: {Ai}",
    azureOpenAiOptions.IsConfigured ? "Azure OpenAI" : "Heuristic fallback (no Azure OpenAI configured)");

// Configure the HTTP request pipeline.
// Serve the OpenAPI document (/openapi/v1.json) and Swagger UI (/swagger) in every
// environment so the API can be explored locally and on the deployed Azure site. If you'd
// rather not expose these publicly, wrap both calls in an `if (app.Environment.IsDevelopment())`.
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "VeneerApp API v1");
    options.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.MapBuyOrderEndpoints();
app.MapSellOrderEndpoints();

app.Run();
