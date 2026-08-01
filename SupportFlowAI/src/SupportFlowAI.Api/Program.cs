using SupportFlowAI.Infrastructure;
using SupportFlowAI.Api.Mcp.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddMvc(options =>
{
   options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddSupportFlowInfrastructure(builder.Configuration);

builder.Services.Configure<McpSecurityOptions>(
    builder.Configuration.GetSection(McpSecurityOptions.SectionName));

builder.Services.PostConfigure<McpSecurityOptions>(options =>
{
    if (string.IsNullOrWhiteSpace(options.ApiKey))
    {
        options.ApiKey =
            Environment.GetEnvironmentVariable("SUPPORTFLOW_MCP_API_KEY")
            ?? string.Empty;
    }
});

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.Stateless = true;
    })
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithPromptsFromAssembly();

builder.Services.AddCors(options =>
{
    options.AddPolicy("McpClients", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Mcp-Session-Id");
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.MapControllers();

app.UseCors("McpClients");

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/mcp"),
    branch =>
    {
        branch.UseMiddleware<McpApiKeyMiddleware>();
    });

app.MapMcp("/mcp");

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "SupportFlowAI",
    mcpEndpoint = "/mcp"
}));

app.Run();
