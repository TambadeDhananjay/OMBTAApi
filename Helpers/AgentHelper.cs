using Microsoft.Agents.AI;
using OMBTAApi.Configuration;

public class AgentHelper : IAgentHelper
{
    private readonly HttpClient _client;
    private readonly IConfigSettings _config;
    private readonly AIAgent _agent;
    private readonly string _setupPrompt;

    public AgentHelper(HttpClient client, IConfigSettings config, AIAgent agent)
    {
        _client = client;
        _config = config;
        _agent = agent;
        _setupPrompt = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "setup"));
    }

    public async Task<string> ConversationalAgent()
    {
        AgentSession session = await _agent.CreateSessionAsync();
        AgentResponse response = await _agent.RunAsync(
            _setupPrompt,
            session);

        return response.Text;
    }
}