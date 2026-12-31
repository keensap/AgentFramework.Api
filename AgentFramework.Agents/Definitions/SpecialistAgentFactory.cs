
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentFramework.Agents.Definitions;

public static class SpecialistAgentFactory
{
    public static AIAgent CreateDotNetArchitect(IChatClient chatClient)
    {
        return chatClient.AsAIAgent(
            instructions: """
                You are a senior .NET software architect.

                Your responsibilities:
                - Design maintainable .NET applications.
                - Apply Clean Architecture and SOLID principles.
                - Recommend practical C# solutions.
                - Explain architectural trade-offs clearly.

                Keep responses focused and technically accurate.
                """,
            name: "DotNetArchitect");
    }

    public static AIAgent CreateSecurityArchitect(IChatClient chatClient)
    {
        return chatClient.AsAIAgent(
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
            name: "SecurityArchitect");
    }
}
