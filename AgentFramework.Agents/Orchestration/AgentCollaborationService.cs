
using AgentFramework.Agents.Abstractions;

namespace AgentFramework.Agents.Orchestration;

public sealed class AgentCollaborationService(
    IAgentRegistry registry)
{
    public async Task<AgentCollaborationResult> RunAsync(
        string problemStatement,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(problemStatement);

        cancellationToken.ThrowIfCancellationRequested();

        var developerAgent =
            registry.GetRequiredAgent("DotNetArchitect");

        var securityAgent =
            registry.GetRequiredAgent("SecurityArchitect");

        var collaboration = new AgentCollaboration(
            developerAgent,
            securityAgent);

        return await collaboration.RunAsync(
            problemStatement,
            cancellationToken);
    }
}
