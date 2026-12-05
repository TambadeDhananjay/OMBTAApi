using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OMBTAApi;

public class AgentFunction
{
    private readonly ILogger<AgentFunction> _logger;
    private readonly IAgentHelper _agentHelper;

    public AgentFunction(
        ILogger<AgentFunction> logger,
        IAgentHelper agentHelper)
    {
        _logger = logger;
        _agentHelper = agentHelper;
    }

    [Function("AgentFunction")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("Called Agent Function.");

        var response = await _agentHelper.ConversationalAgent();
        return new ContentResult
        {
            Content = response,
            ContentType = "text/plain",
            StatusCode = StatusCodes.Status200OK
        };
    }
}
