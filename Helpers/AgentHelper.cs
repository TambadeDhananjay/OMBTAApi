using Microsoft.Extensions.AI;
using Microsoft.Agents.AI;
using OMBTAApi.Configuration;

public class AgentHelper : IAgentHelper
{
    private readonly HttpClient _client;
    private readonly IConfigSettings _config;
    private readonly AIAgent _agent;

    public AgentHelper(HttpClient client, IConfigSettings config, AIAgent agent)
    {
        _client = client;
        _config = config;
        _agent = agent;
    }

    public async Task<string> ConversationalAgent()
    {
        AgentSession session = await _agent.CreateSessionAsync();
        AgentResponse response = await _agent.RunAsync(
            "what is latest EOD price of ACUTAAS stock",
            session);

        return response.Text;
    }
}