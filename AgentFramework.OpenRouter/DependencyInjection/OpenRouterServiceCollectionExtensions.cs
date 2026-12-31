
using AgentFramework.OpenRouter.Client;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace AgentFramework.OpenRouter.DependencyInjection;

public static class OpenRouterServiceCollectionExtensions
{
    public static IServiceCollection AddOpenRouter(
        this IServiceCollection services,
        OpenRouterOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);

        services.AddSingleton(options);

        services.AddSingleton<OpenRouterClientFactory>();

        services.AddSingleton(provider =>
            provider.GetRequiredService<OpenRouterClientFactory>()
                .CreateChatClient());

        services.AddSingleton<IChatClient>(provider =>
            provider.GetRequiredService<OpenAI.Chat.ChatClient>()
                .AsIChatClient());

        return services;
    }
}
