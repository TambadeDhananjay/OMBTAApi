using Microsoft.Extensions.Configuration;
using OMBTAApi.Configuration;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OllamaSharp;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("local.settings.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables();

var configSettings = ConfigSettings.Load(builder.Configuration);
builder.Services.AddSingleton(configSettings);
builder.Services.AddHttpClient<IBSDataService, BSDataService>();
builder.Services.AddDistributedMemoryCache();

using var chatHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11434"),
    Timeout = TimeSpan.FromMinutes(2)
};

using IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
    new OllamaApiClient(new Uri("http://localhost:11434"), configSettings.EmbeddingModel);

var model = configSettings.OllamaModel;

// Register the AI client with full middleware pipeline
builder.Services.AddChatClient(services =>
{
    var cache = services.GetRequiredService<IDistributedCache>();
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    IChatClient chatClient = new OllamaApiClient(chatHttpClient, model);
    
    return chatClient
        .AsBuilder()                                            // Start building the pipeline
        .ConfigureOptions(opt => opt.Temperature = 0.7f)        // default options for the model
        .ConfigureOptions(opt => opt.MaxOutputTokens = 500)     // default options for the model
        .UseDistributedCache(cache)                             // Add caching (can use redish cache as well)
        .UseFunctionInvocation()                                // Add function calling
        .UseLogging(loggerFactory)                              // Add simple logging
        .UseOpenTelemetry(sourceName: "GenAi ChatApp")          // Add telemetry
        .Build(services);                                       // Create the final client
});

builder.ConfigureFunctionsWebApplication();

builder.Build().Run();
