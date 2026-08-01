namespace SupportFlowAI.Api.Mcp.Contracts;

public sealed record McpTicketData(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string Priority,
    string Status,
    DateTime CreatedAt
);

public sealed record McpTicketListItem(
    Guid Id,
    string Title,
    string Category,
    string Priority,
    string Status,
    DateTime CreatedAt
);

public sealed record McpTicketStatistics(
    int Total,
    int Open,
    int InProgress,
    int Resolved,
    int Closed,
    int Critical,
    int HighPriority
);
