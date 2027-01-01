
using AgentFramework.Agents.Abstractions;
using Microsoft.Agents.AI;

namespace AgentFramework.Agents.Registry;

public sealed class AgentRegistry : IAgentRegistry
{
    private readonly IReadOnlyDictionary<string, AIAgent> _agents;

    public AgentRegistry(IEnumerable<AIAgent> agents)
    {
        ArgumentNullException.ThrowIfNull(agents);

        var registry = new Dictionary<string, AIAgent>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var agent in agents)
        {
            if (string.IsNullOrWhiteSpace(agent.Name))
            {
                throw new InvalidOperationException(
                    "Every registered agent must have a name.");
            }

            if (!registry.TryAdd(agent.Name, agent))
            {
                throw new InvalidOperationException(
                    $"Duplicate agent registration: '{agent.Name}'.");
            }
        }

        _agents = registry;
    }

    public AIAgent GetRequiredAgent(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!_agents.TryGetValue(name, out var agent))
        {
            throw new KeyNotFoundException(
                $"Agent '{name}' is not registered.");
        }

        return agent;
    }

    public bool TryGetAgent(string name, out AIAgent? agent)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            agent = null;
            return false;
        }

        return _agents.TryGetValue(name, out agent);
    }
}
