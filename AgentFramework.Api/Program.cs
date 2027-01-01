
using AgentFramework.Agents.Abstractions;
using AgentFramework.Agents.Definitions;
using AgentFramework.Agents.Orchestration;
using AgentFramework.Agents.Registry;
using AgentFramework.OpenRouter.Client;
using AgentFramework.OpenRouter.DependencyInjection;
using DotNetEnv;
using Microsoft.Agents.AI;


// Load local environment variables before creating the builder.
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
    == Environments.Development)
{
    Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

// Register model provider.
builder.Services.AddOpenRouter();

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

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Instance =
            context.HttpContext.Request.Path;

        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;
    };
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Architect endpoint.
app.MapPost("/api/agents/architect", async (
    AskRequest request,
    IAgentRegistry registry,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["message"] = ["Message cannot be empty."]
            });
    }

    var agent = registry.GetRequiredAgent("DotNetArchitect");

    var session = await agent.CreateSessionAsync(cancellationToken);

    var response = await agent.RunAsync(
        request.Message,
        session,
        cancellationToken: cancellationToken);

    return Results.Ok(new
    {
        Agent = agent.Name,
        Answer = response.ToString()
    });
});

// Security architect endpoint.
app.MapPost("/api/agents/security", async (
    AskRequest request,
    IAgentRegistry registry,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["message"] = ["Message cannot be empty."]
            });
    }

    var agent = registry.GetRequiredAgent("SecurityArchitect");

    var session = await agent.CreateSessionAsync(cancellationToken);

    var response = await agent.RunAsync(
        request.Message,
        session,
        cancellationToken: cancellationToken);

    return Results.Ok(new
    {
        Agent = agent.Name,
        Answer = response.ToString()
    });
});


app.MapPost("/api/agents/collaborate", async (
    CollaborationRequest request,
    AgentCollaborationService collaboration,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["message"] = ["Message cannot be empty."]
            });
    }

    var result = await collaboration.RunAsync(
        request.Message,
        cancellationToken);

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
