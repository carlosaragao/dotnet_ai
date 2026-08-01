using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SupportFlowAI.Api.Mcp.Contracts;
using SupportFlowAI.Application.Interfaces;
using SupportFlowAI.Domain.Enums;

namespace SupportFlowAI.Api.Mcp.Tools;

[McpServerToolType]
public sealed class TicketMcpTools
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<TicketMcpTools> _logger;

    public TicketMcpTools(
        ITicketRepository ticketRepository,
        ILogger<TicketMcpTools> logger)
    {
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    [McpServerTool(
        Name = "get_ticket",
        UseStructuredContent = true)]
    [Description(
        "Obtém os detalhes de um chamado pelo identificador. " +
        "Use esta ferramenta antes de responder perguntas sobre um chamado específico.")]
    public async Task<McpTicketData> GetTicketAsync(
        [Description("Identificador do chamado no formato GUID.")]
        string ticketId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "MCP tool get_ticket executada para o chamado {TicketId}",
            ticketId);

        if (!Guid.TryParse(ticketId, out var parsedTicketId))
        {
            throw new McpException(
                "O ticketId informado não é um GUID válido.");
        }

        var ticket = await _ticketRepository.GetByIdAsync(
            parsedTicketId,
            cancellationToken);

        if (ticket is null)
        {
            throw new McpException(
                $"O chamado {ticketId} não foi encontrado.");
        }

        return new McpTicketData(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Category.ToString(),
            ticket.Priority.ToString(),
            ticket.Status.ToString(),
            ticket.CreatedAt);
    }

    [McpServerTool(
        Name = "list_open_tickets",
        UseStructuredContent = true)]
    [Description(
        "Lista todos os chamados abertos ou em andamento. " +
        "Use esta ferramenta para analisar fila, prioridade e volume de chamados.")]
    public async Task<IReadOnlyCollection<McpTicketListItem>> ListOpenTicketsAsync(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("MCP tool list_open_tickets executada.");

        var tickets = await _ticketRepository.ListAsync(cancellationToken);

        return tickets
            .Where(ticket =>
                ticket.Status is TicketStatus.Open or TicketStatus.InProgress)
            .OrderByDescending(ticket => ticket.Priority)
            .ThenBy(ticket => ticket.CreatedAt)
            .Select(ticket => new McpTicketListItem(
                ticket.Id,
                ticket.Title,
                ticket.Category.ToString(),
                ticket.Priority.ToString(),
                ticket.Status.ToString(),
                ticket.CreatedAt))
            .ToList();
    }

    [McpServerTool(
        Name = "get_ticket_statistics",
        UseStructuredContent = true)]
    [Description(
        "Retorna estatísticas consolidadas da fila de chamados.")]
    public async Task<McpTicketStatistics> GetTicketStatisticsAsync(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("MCP tool get_ticket_statistics executada.");

        var tickets = await _ticketRepository.ListAsync(cancellationToken);

        return new McpTicketStatistics(
            Total: tickets.Count,
            Open: tickets.Count(ticket => ticket.Status == TicketStatus.Open),
            InProgress: tickets.Count(
                ticket => ticket.Status == TicketStatus.InProgress),
            Resolved: tickets.Count(
                ticket => ticket.Status == TicketStatus.Resolved),
            Closed: tickets.Count(
                ticket => ticket.Status == TicketStatus.Closed),
            Critical: tickets.Count(
                ticket => ticket.Priority == TicketPriority.Critical),
            HighPriority: tickets.Count(
                ticket => ticket.Priority == TicketPriority.High));
    }
}
