
using AgentFramework.Agents.Abstractions;
using AgentFramework.Agents.Definitions;
using AgentFramework.Agents.Orchestration;
using AgentFramework.Agents.Registry;
using AgentFramework.OpenRouter.Client;
using AgentFramework.OpenRouter.DependencyInjection;
using DotNetEnv;
using Microsoft.Agents.AI;

var builder = WebApplication.CreateBuilder(args);

// Load local .env file during local development.
if (builder.Environment.IsDevelopment())
{
    Env.Load();
}

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is missing.");

var baseUrl = Environment.GetEnvironmentVariable("OPENAI_BASE_URL")
    ?? throw new InvalidOperationException("OPENAI_BASE_URL is missing.");

var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is missing.");

// Register model provider.
builder.Services.AddOpenRouter(new OpenRouterOptions
{
    ApiKey = apiKey,
    BaseUrl = baseUrl,
    Model = model
});

// Register specialist agents.
builder.Services.AddSingleton<AIAgent>(provider =>
    SpecialistAgentFactory.CreateDotNetArchitect(
        provider.GetRequiredService<Microsoft.Extensions.AI.IChatClient>()));

builder.Services.AddSingleton<AIAgent>(provider =>
    SpecialistAgentFactory.CreateSecurityArchitect(
        provider.GetRequiredService<Microsoft.Extensions.AI.IChatClient>()));

// Register orchestration
builder.Services.AddScoped<AgentCollaborationService>();

// Register agent registry.
builder.Services.AddSingleton<IAgentRegistry, AgentRegistry>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Architect endpoint.
app.MapPost("/api/agents/architect", async (
    AskRequest request,
    IAgentRegistry registry) =>
{
    var agent = registry.GetRequiredAgent("DotNetArchitect");

    var session = await agent.CreateSessionAsync();

    var response = await agent.RunAsync(
        request.Message,
        session);

    return Results.Ok(new
    {
        Agent = agent.Name,
        Answer = response.ToString()
    });
});

// Security architect endpoint.
app.MapPost("/api/agents/security", async (
    AskRequest request,
    IAgentRegistry registry) =>
{
    var agent = registry.GetRequiredAgent("SecurityArchitect");

    var session = await agent.CreateSessionAsync();

    var response = await agent.RunAsync(
        request.Message,
        session);

    return Results.Ok(new
    {
        Agent = agent.Name,
        Answer = response.ToString()
    });
});


app.MapPost("/api/agents/collaborate", async (
    CollaborationRequest request,
    AgentCollaborationService collaboration) =>
{
    var result = await collaboration.RunAsync(
        request.Message);

    return Results.Ok(new
    {
        ArchitectureProposal = result.ArchitectureProposal,
        SecurityReview = result.SecurityReview,
        RevisedArchitecture = result.RevisedArchitecture
    });
});

app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Application = "AgentFramework.Api",
    Timestamp = DateTimeOffset.UtcNow
}));

app.Run();

public record AskRequest(string Message);

public record CollaborationRequest(string Message);
