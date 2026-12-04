using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OMBTAApi;

public class TestFunction
{
    private readonly ILogger<TestFunction> _logger;
    private readonly IBSDataService _BSDataService;

    public TestFunction(
        ILogger<TestFunction> logger,
        IBSDataService BSDataService)
    {
        _logger = logger;
        _BSDataService = BSDataService;
    }

    [Function("TestFunction")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var response = await _BSDataService.GetStockDetail("ACUTAAS");
        var content = await response.Content.ReadAsStringAsync();
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";

        return new ContentResult
        {
            Content = content,
            ContentType = contentType,
            StatusCode = (int)response.StatusCode
        };
    }
}
