
using Microsoft.Agents.AI;

namespace AgentFramework.Agents.Abstractions;

public interface IAgentRegistry
{
    AIAgent GetRequiredAgent(string name);

    bool TryGetAgent(string name, out AIAgent? agent);
}
