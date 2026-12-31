
using DotNetEnv;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

Env.Load();

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is missing.");

var baseUrl = Environment.GetEnvironmentVariable("OPENAI_BASE_URL")
    ?? throw new InvalidOperationException("OPENAI_BASE_URL is missing.");

var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is missing.");

var options = new OpenAIClientOptions
{
    Endpoint = new Uri(baseUrl)
};

var client = new OpenAIClient(
    new System.ClientModel.ApiKeyCredential(apiKey),
    options);

var chatClient = client.GetChatClient(model);

await CircuitBreakerDemo.RunAsync();

var services = new ServiceCollection();

// services.AddHttpClient("ResilientApi")
//     .AddStandardResilienceHandler();
services.AddHttpClient("ResilientApi")
    .AddStandardResilienceHandler(options =>
    {
        options.CircuitBreaker.MinimumThroughput = 3;
        options.CircuitBreaker.FailureRatio = 0.5;
        options.CircuitBreaker.SamplingDuration =
            TimeSpan.FromSeconds(30);

        options.CircuitBreaker.BreakDuration =
            TimeSpan.FromSeconds(15);

        options.Retry.OnRetry = args =>
        {
            Console.WriteLine(
                $"[HTTP Retry] Attempt: {args.AttemptNumber}, " +
                $"Delay: {args.RetryDelay.TotalSeconds:F2}s");

            return default;
        };
        Console.WriteLine(
            $"Circuit sampling duration: " +
            $"{options.CircuitBreaker.SamplingDuration}");

        Console.WriteLine(
            $"Circuit minimum throughput: " +
            $"{options.CircuitBreaker.MinimumThroughput}");
    });

var serviceProvider = services.BuildServiceProvider();

var httpClient = serviceProvider
    .GetRequiredService<IHttpClientFactory>()
    .CreateClient("ResilientApi");

var httpTools = new AgentHttpTools(httpClient);

try
{
    // var response = await httpClient.GetAsync(
    //     "https://httpbin.org/get");

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    var response = await httpClient.GetAsync(
        "https://httpbin.org/status/503");

    stopwatch.Stop();

    Console.WriteLine(
        $"HTTP Status: {(int)response.StatusCode} {response.StatusCode}");

    Console.WriteLine(
        $"Total elapsed: {stopwatch.Elapsed.TotalSeconds:F2} seconds");

    Console.WriteLine(
        $"HTTP Status: {(int)response.StatusCode} {response.StatusCode}");
}
catch (Exception ex)
{
    Console.WriteLine($"HTTP request failed: {ex.Message}");
}

Console.WriteLine("\nWaiting 17 seconds for circuit recovery...");

await Task.Delay(TimeSpan.FromSeconds(17));

try
{
    var recoveryResponse = await httpClient.GetAsync(
        "https://httpbin.org/get");

    Console.WriteLine(
        $"Recovery HTTP Status: {(int)recoveryResponse.StatusCode}");
}
catch (Exception ex)
{
    Console.WriteLine($"Recovery failed: {ex.Message}");
}

// AIAgent agent = chatClient.AsAIAgent(
//     instructions: "You are a helpful AI assistant. Keep answers concise.",
//     name: "OpenRouterAssistant");
AIAgent agent = chatClient.AsAIAgent(
    instructions: """
        You are a helpful AI assistant.
        When the user asks about weather, use the GetWeather tool.
        Do not invent weather information.
        """,
    name: "OpenRouterAssistant",
    tools: [
            AIFunctionFactory.Create(AgentTools.GetWeather),
            AIFunctionFactory.Create(AgentTools.ConvertCurrency),
            AIFunctionFactory.Create(AgentTools.SimulateFailure),
            AIFunctionFactory.Create(httpTools.GetExternalData)
        ]
    );

Console.WriteLine("Agent ready. Type 'exit' to quit.");

var session = await agent.CreateSessionAsync();
while (true)
{
    Console.Write("\nYou: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    try
    {
        var response = await agent.RunAsync(input, session);
        Console.WriteLine($"\nAssistant: {response}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
    }
}
