using DotNetEnv;
using OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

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

Console.WriteLine($"Connected to model: {model}");

AIAgent developerAgent = chatClient.AsAIAgent(
    instructions: """
        You are a senior .NET software architect.

        Your responsibilities:
        - Design maintainable .NET applications.
        - Apply Clean Architecture and SOLID principles.
        - Recommend practical C# solutions.
        - Explain architectural trade-offs clearly.

        Keep responses focused and technically accurate.
        """,
    name: "DotNetArchitect"
);
Console.WriteLine($"Agent created: {developerAgent.Name}");

AIAgent securityAgent = chatClient.AsAIAgent(
    instructions: """
        You are a senior application security architect.

        Your responsibilities:
        - Identify application security risks.
        - Apply OWASP security principles.
        - Review authentication and authorization designs.
        - Recommend secure coding practices.
        - Explain vulnerabilities and mitigations.

        Focus on practical .NET application security.
        """,
    name: "SecurityArchitect"
);
Console.WriteLine($"Agent created: {securityAgent.Name}");

// var session = await developerAgent.CreateSessionAsync();

// var response = await developerAgent.RunAsync(
//     "Design a high-level architecture for a multi-tenant SaaS application using .NET 10 and PostgreSQL. only a short answer of design diagram",
//     session
// );

// Console.WriteLine("\nAgent Response:");
// Console.WriteLine(response);

// var followUp = await developerAgent.RunAsync(
//     "Which database did I specify for the application?",
//     session
// );

// Console.WriteLine("\nFollow-up:");
// Console.WriteLine(followUp);

// var securitySession = await securityAgent.CreateSessionAsync();

// var task = """
//     Design authentication and authorization for a multi-tenant
//     SaaS application, design only, short answer.
//     """;

// var architectureResponse = await developerAgent.RunAsync(
//     task,
//     session
// );

// var securityResponse = await securityAgent.RunAsync(
//     task,
//     securitySession
// );

// Console.WriteLine("\n=== Architecture Agent ===");
// Console.WriteLine(architectureResponse);

// Console.WriteLine("\n=== Security Agent ===");
// Console.WriteLine(securityResponse);
//======================================================================
// var devSession = await developerAgent.CreateSessionAsync();
// var securitySession = await securityAgent.CreateSessionAsync();

// // Give each session different information.
// await developerAgent.RunAsync(
//     "Remember this session code: DEV-731-ORBIT. Do not forget it.",
//     devSession
// );

// await securityAgent.RunAsync(
//     "Remember this session code: SEC-284-COBALT. Do not forget it.",
//     securitySession
// );

// // Retrieve information from each session.
// var devResult = await developerAgent.RunAsync(
//     "What was the session code I asked you to remember?",
//     devSession
// );

// var securityResult = await securityAgent.RunAsync(
//     "What was the session code I asked you to remember?",
//     securitySession
// );

// // Cross-session isolation test.
// var devCrossTest = await developerAgent.RunAsync(
//     "Do you know the session code given to the Security Architect?",
//     devSession
// );

// var securityCrossTest = await securityAgent.RunAsync(
//     "Do you know the session code given to the .NET Architect?",
//     securitySession
// );

// Console.WriteLine($"Developer session: {devResult}");
// Console.WriteLine($"Security session: {securityResult}");
// Console.WriteLine($"Developer cross-test: {devCrossTest}");
// Console.WriteLine($"Security cross-test: {securityCrossTest}");

//======================================================================
// Create fresh sessions for this collaboration.
var architectureSession = await developerAgent.CreateSessionAsync();
var reviewSession = await securityAgent.CreateSessionAsync();

// Step 1: Developer agent creates the proposal.
var architecture = await developerAgent.RunAsync(
    """
    Propose an authentication and authorization architecture
    for a multi-tenant SaaS application.

    Keep the proposal concise. Focus on tenant isolation,
    authentication, authorization and role management.
    """,
    architectureSession
);

Console.WriteLine("\n=== Architecture Proposal ===");
Console.WriteLine(architecture);

// Step 2: Security agent reviews the proposal.
var review = await securityAgent.RunAsync(
    $"""
    Review the following architecture proposal from a security
    perspective.

    Identify security risks, missing controls and improvements.

    Architecture proposal:
    {architecture}
    """,
    reviewSession
);

Console.WriteLine("\n=== Security Review ===");
Console.WriteLine(review);

var revisedArchitecture = await developerAgent.RunAsync(
    $"""
    Revise your original architecture proposal using the
    following security review.

    Original architecture:
    {architecture}

    Security review:
    {review}

    Address valid findings and explain which recommendations
    you incorporated.

    Produce the revised architecture.
    """,
    architectureSession
);

Console.WriteLine("\n=== Revised Architecture ===");
Console.WriteLine(revisedArchitecture);