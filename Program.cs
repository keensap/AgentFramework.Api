using DotNetEnv;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;


var builder = WebApplication.CreateBuilder(args);

// Load local environment variables
Env.Load();

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is missing.");

var baseUrl = Environment.GetEnvironmentVariable("OPENAI_BASE_URL")
    ?? throw new InvalidOperationException("OPENAI_BASE_URL is missing.");

var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is missing.");

// Initialize OpenRouter client
var options = new OpenAIClientOptions
{
    Endpoint = new Uri(baseUrl)
};

var client = new OpenAIClient(
    new System.ClientModel.ApiKeyCredential(apiKey),
    options);

var chatClient = client.GetChatClient(model);

// Register specialist agent
builder.Services.AddSingleton<AIAgent>(_ =>
    chatClient.AsAIAgent(
        instructions: """
            You are a senior .NET software architect.
            Provide practical, accurate architecture guidance.
            Focus on Clean Architecture, SOLID principles
            and maintainable C# solutions.
            """,
        name: "DotNetArchitect"
    ));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// app.MapGet("/weatherforecast", () =>
// {
//     var forecast =  Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// })
// .WithName("GetWeatherForecast");

app.MapPost("/api/agents/architect", async (
    AskRequest request,
    AIAgent agent) =>
{
    var session = await agent.CreateSessionAsync();

    var response = await agent.RunAsync(
        request.Message,
        session
    );

    return Results.Ok(new
    {
        Agent = agent.Name,
        Answer = response.ToString()
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "AgentFramework.Api",
        Timestamp = DateTimeOffset.UtcNow
    });
});

app.Run();

public record AskRequest(string Message);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
