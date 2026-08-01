using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;
using SupportFlowAI.Agent.Configuration;
using System.ClientModel;

var configuration = AgentConfiguration.FromEnvironment();

Console.WriteLine("Conectando ao MCP Server...");

var transport = new HttpClientTransport(
    new HttpClientTransportOptions
    {
        Endpoint = new Uri(configuration.McpServerUrl),
        TransportMode = HttpTransportMode.StreamableHttp,
        ConnectionTimeout = TimeSpan.FromSeconds(30),
        AdditionalHeaders = new Dictionary<string, string>
        {
            ["X-MCP-API-KEY"] = configuration.McpServerApiKey
        }
    });

await using var mcpClient = await McpClient.CreateAsync(transport);

Console.WriteLine("Conexão com o MCP Server estabelecida.");

var mcpTools = await mcpClient.ListToolsAsync();

Console.WriteLine();
Console.WriteLine("Tools encontradas:");

foreach (var tool in mcpTools)
{
    Console.WriteLine($"- {tool.Name}");
    Console.WriteLine($"  {tool.Description}");
}

if (mcpTools.Count == 0)
{
    throw new InvalidOperationException(
        "O MCP Server não disponibilizou nenhuma tool.");
}

var openAiClient = new OpenAIClient(
    new ApiKeyCredential(configuration.FoundryApiKey),
    new OpenAIClientOptions
    {
        Endpoint = new Uri(configuration.FoundryEndpoint)
    });

var openAiChatClient = openAiClient.GetChatClient(
    configuration.FoundryModel);

IChatClient chatClient = openAiChatClient.AsIChatClient();

var agentTools = mcpTools
    .Cast<AITool>()
    .ToList();

AIAgent agent = chatClient.AsAIAgent(
    name: "SupportFlowAgent",
    description:
        "Agente responsável por consultar e analisar chamados da SupportFlow AI.",
    instructions: """
        Você é um agente especializado em suporte corporativo.

        Você possui acesso às ferramentas do MCP Server SupportFlow.

        Regras obrigatórias:

        1. Sempre use as ferramentas quando a pergunta envolver
           chamados, filas, prioridades, status ou métricas.

        2. Não invente chamados, identificadores, categorias,
           prioridades ou métricas.

        3. Para perguntas sobre chamado específico,
           use get_ticket.

        4. Para perguntas sobre a fila,
           use list_open_tickets.

        5. Para métricas consolidadas,
           use get_ticket_statistics.

        6. Responda em português.

        7. Explique brevemente quais dados retornados pelas
           ferramentas justificam sua conclusão.
        """,
    tools: agentTools);

Console.WriteLine();
Console.WriteLine("SupportFlow Agent iniciado.");
Console.WriteLine("Digite 'sair' para encerrar.");
Console.WriteLine();

while (true)
{
    Console.Write("Usuário: ");

    var prompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(prompt))
        continue;

    if (prompt.Equals(
            "sair",
            StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        var response = await agent.RunAsync(prompt);

        Console.WriteLine();
        Console.WriteLine("Agente:");
        Console.WriteLine(response);
        Console.WriteLine();
    }
    catch (Exception exception)
    {
        Console.WriteLine();
        Console.WriteLine($"Erro: {exception.Message}");
        Console.WriteLine();
    }
}