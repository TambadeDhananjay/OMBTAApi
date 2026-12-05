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
        if (string.IsNullOrWhiteSpace(response))
        {
            _logger.LogWarning("The agent completed without producing a text response.");
            return new ContentResult
            {
                Content = "The AI agent completed without producing a text response. Check the model and tool logs, then retry.",
                ContentType = "text/plain",
                StatusCode = StatusCodes.Status502BadGateway
            };
        }

        return new ContentResult
        {
            Content = response,
            ContentType = "text/plain",
            StatusCode = StatusCodes.Status200OK
        };
    }
}
