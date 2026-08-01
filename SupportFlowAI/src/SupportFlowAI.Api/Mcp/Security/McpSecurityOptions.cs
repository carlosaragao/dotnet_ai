namespace SupportFlowAI.Api.Mcp.Security;

public sealed class McpSecurityOptions
{
    public const string SectionName = "McpSecurity";

    public string ApiKey { get; set; } = string.Empty;
    public string HeaderName { get; set; } = "X-MCP-API-KEY";
}