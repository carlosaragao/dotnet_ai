using System.ComponentModel;
using ModelContextProtocol.Server;

namespace SupportFlowAI.Api.Mcp.Prompts;

[McpServerPromptType]
public static class SupportFlowMcpPrompts
{
    [McpServerPrompt(Name = "triage_ticket")]
    [Description(
        "Prompt orientado à triagem completa de um chamado.")]
    public static string TriageTicket(
        [Description("Identificador GUID do chamado.")]
        string ticketId)
    {
        return $"""
        Faça a triagem completa do chamado {ticketId}.

        Primeiro, use a tool get_ticket para obter os dados reais.

        Depois, informe:

        - resumo do problema;
        - categoria provável;
        - prioridade;
        - justificativa;
        - equipe recomendada;
        - próxima ação;
        - resposta inicial ao usuário.

        Não invente informações que não estejam no chamado.
        """;
    }
}