using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace SupportFlowAI.Api.Mcp.Security;

public sealed class McpApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public McpApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IOptions<McpSecurityOptions> options)
    {
        var securityOptions = options.Value;

        if (string.IsNullOrWhiteSpace(securityOptions.ApiKey))
        {
            throw new InvalidOperationException(
                "A chave de autenticação do MCP Server não foi configurada.");
        }

        if (!context.Request.Headers.TryGetValue(
                securityOptions.HeaderName,
                out var providedHeader))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

            await context.Response.WriteAsJsonAsync(new
            {
                error = $"Header {securityOptions.HeaderName} não informado."
            });

            return;
        }

        var providedKey = providedHeader.ToString();

        if (!IsValidKey(providedKey, securityOptions.ApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Chave de acesso MCP inválida."
            });

            return;
        }

        await _next(context);
    }

    private static bool IsValidKey(string provided, string expected)
    {
        var providedBytes = Encoding.UTF8.GetBytes(provided);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);

        return providedBytes.Length == expectedBytes.Length
            && CryptographicOperations.FixedTimeEquals(
                providedBytes,
                expectedBytes);
    }
}