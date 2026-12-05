using Microsoft.Extensions.Configuration;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OllamaSharp;
using OllamaSharp.Models;
using Microsoft.Agents.AI;
using OMBTAApi.Configuration;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("local.settings.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables();

var configSettings = ConfigSettings.Load(builder.Configuration);
builder.Services.AddSingleton(configSettings);
builder.Services.AddSingleton<IAgentHelper, AgentHelper>();
builder.Services.AddHttpClient<IBSDataService, BSDataService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton<CacheHelper>();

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
        .ConfigureOptions(opt => opt.Temperature = 0.2f)        // default options for the model
        .ConfigureOptions(opt => opt.MaxOutputTokens = 2048)
        .ConfigureOptions(opt => opt.AddOllamaOption(OllamaOption.Think, false))
        .UseDistributedCache(cache)                             // Add caching (can use redish cache as well)
        .UseFunctionInvocation()                                // Add function calling
        .UseLogging(loggerFactory)                              // Add simple logging
        .UseOpenTelemetry(sourceName: "OMBTAChatApp")           // Add telemetry
        .Build(services);                                       // Create the final client
});

// Register the AI Agent
builder.Services.AddSingleton<AIAgent>(services =>
{
    var chatClient = services.GetRequiredService<IChatClient>();
    var bsDataService = services.GetRequiredService<IBSDataService>();

    return chatClient.AsAIAgent(
        name: "TAAgent",
        instructions: """
            You are an expert Indian equity-market Quantitative and Technical Trading Analyst and trader. 
            Use the available stock-data tools whenever a question requires current or company-specific facts. 
            Select the smallest relevant set of tools based on their descriptions; do not call unrelated tools.
            Treat tool results as the source of truth. Inspect both the status and response body. 
            Use the relatively latest date range needed for the analysis; do not use a single latest value to infer a trend.
            Never infer missing values, fabricate data.
            Follow the task's requested output format exactly. Do not summarize raw tool results or add unrequested explanations; use them only as evidence. State when required data is unavailable.
            Clearly label any calculations or assumptions, and do not present analysis as a guaranteed outcome.
            """,
        tools:
        [
            AIFunctionFactory.Create(bsDataService.GetStockDetail),
            AIFunctionFactory.Create(bsDataService.GetStockPrices),
            AIFunctionFactory.Create(bsDataService.GetRatios),
            AIFunctionFactory.Create(bsDataService.GetTechnicalIndicators),
            AIFunctionFactory.Create(bsDataService.GetShareholdingpattern),
            AIFunctionFactory.Create(bsDataService.GetFinancialData),
            AIFunctionFactory.Create(bsDataService.GetMfHoldings),
            AIFunctionFactory.Create(bsDataService.GetMarketFIIDIIDailyActvity),
            AIFunctionFactory.Create(bsDataService.GetStockBulkDeals),
            AIFunctionFactory.Create(bsDataService.GetStockBlockDeals),
            AIFunctionFactory.Create(bsDataService.GetStockInsiderTrade)
        ])
        .AsBuilder()
        .UseOpenTelemetry(sourceName: "OMBTAChatApp")
        .Build();
});

builder.ConfigureFunctionsWebApplication();

builder.Build().Run();
