
using Microsoft.Agents.AI;

namespace AgentFramework.Agents;

public sealed class AgentCollaboration(
    AIAgent developerAgent,
    AIAgent securityAgent)
{
    public async Task<AgentCollaborationResult> RunAsync(
        string problemStatement,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(problemStatement);

        cancellationToken.ThrowIfCancellationRequested();

        // Create independent sessions.
        var architectureSession =
            await developerAgent.CreateSessionAsync(cancellationToken);

        var reviewSession =
            await securityAgent.CreateSessionAsync(cancellationToken);

        // Step 1: Architecture proposal.
        var architecture = await developerAgent.RunAsync(
            $"""
            Propose an authentication and authorization architecture
            for the following application:

            {problemStatement}

            Keep the proposal concise. Focus on tenant isolation,
            authentication, authorization and role management.
            """,
            architectureSession,
            cancellationToken: cancellationToken);

        // Step 2: Security review.
        var review = await securityAgent.RunAsync(
            $"""
            Review the following architecture proposal from a
            security perspective.

            Identify security risks, missing controls and improvements.

            Architecture proposal:
            {architecture}
            """,
            reviewSession,
            cancellationToken: cancellationToken);

        // Step 3: Revise the architecture.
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
            architectureSession,
            cancellationToken: cancellationToken);

        return new AgentCollaborationResult(
            architecture.ToString(),
            review.ToString(),
            revisedArchitecture.ToString());
    }
}

public sealed record AgentCollaborationResult(
    string ArchitectureProposal,
    string SecurityReview,
    string RevisedArchitecture);
