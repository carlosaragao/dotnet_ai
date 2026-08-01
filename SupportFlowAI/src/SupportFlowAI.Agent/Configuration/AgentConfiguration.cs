namespace SupportFlowAI.Agent.Configuration;

public sealed record AgentConfiguration(
    string McpServerUrl,
    string McpServerApiKey,
    string FoundryEndpoint,
    string FoundryApiKey,
    string FoundryModel)
{
    public static AgentConfiguration FromEnvironment()
    {
        return new AgentConfiguration(
            McpServerUrl: GetRequiredVariable("SUPPORTFLOW_MCP_URL"),
            McpServerApiKey: GetRequiredVariable(
                "SUPPORTFLOW_MCP_API_KEY"),
            FoundryEndpoint: NormalizeEndpoint(
                GetRequiredVariable("FOUNDRY_AI_ENDPOINT")),
            FoundryApiKey: GetRequiredVariable(
                "FOUNDRY_AI_API_KEY"),
            FoundryModel: GetRequiredVariable(
                "FOUNDRY_AI_MODEL"));
    }

    private static string GetRequiredVariable(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"A variável de ambiente {name} não foi configurada.");
        }

        return value;
    }

    private static string NormalizeEndpoint(string endpoint)
    {
        return endpoint.EndsWith('/')
            ? endpoint
            : endpoint + "/";
    }
}