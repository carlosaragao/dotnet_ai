using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using SupportFlowAI.Application.Interfaces;

namespace SupportFlowAI.Api.Mcp.Resources;

[McpServerResourceType]
public sealed class SupportFlowMcpResources
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly ITicketRepository _ticketRepository;

    public SupportFlowMcpResources(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    [McpServerResource(
        UriTemplate = "supportflow://tickets/{ticketId}",
        Name = "SupportFlow Ticket",
        MimeType = "application/json")]
    [Description(
        "Representação de leitura de um chamado da SupportFlow AI.")]
    public async Task<TextResourceContents> GetTicketResourceAsync(
        string ticketId,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(ticketId, out var parsedTicketId))
        {
            throw new ArgumentException(
                "O ticketId informado não é um GUID válido.");
        }

        var ticket = await _ticketRepository.GetByIdAsync(
            parsedTicketId,
            cancellationToken);

        if (ticket is null)
            throw new KeyNotFoundException("Chamado não encontrado.");

        var content = JsonSerializer.Serialize(
            new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                Category = ticket.Category.ToString(),
                Priority = ticket.Priority.ToString(),
                Status = ticket.Status.ToString(),
                ticket.CreatedAt
            },
            JsonOptions);

        return new TextResourceContents
        {
            Uri = $"supportflow://tickets/{ticketId}",
            MimeType = "application/json",
            Text = content
        };
    }

    [McpServerResource(
        UriTemplate = "supportflow://policies/triage",
        Name = "SupportFlow Triage Policy",
        MimeType = "text/markdown")]
    [Description(
        "Política interna de triagem e priorização de chamados.")]
    public static string GetTriagePolicy()
    {
        return """
        # Política de triagem da SupportFlow AI

        ## Prioridade crítica

        Use prioridade crítica quando houver:

        - indisponibilidade geral;
        - erro que afete diversos usuários;
        - risco financeiro ou de segurança;
        - perda ou exposição de dados.

        ## Prioridade alta

        Use prioridade alta quando:

        - o usuário estiver bloqueado;
        - uma função importante estiver indisponível;
        - houver impacto operacional relevante.

        ## Prioridades média e baixa

        Solicitações administrativas, dúvidas ou problemas com alternativa
        operacional podem receber prioridade média ou baixa.
        """;
    }
}