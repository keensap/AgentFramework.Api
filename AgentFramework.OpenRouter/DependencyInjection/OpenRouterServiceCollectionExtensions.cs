using AgentFramework.OpenRouter.Client;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace AgentFramework.OpenRouter.DependencyInjection;

public static class OpenRouterServiceCollectionExtensions
{
    public static IServiceCollection AddOpenRouter(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<OpenRouterOptions>()
            .BindConfiguration(OpenRouterOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(
                options =>
                    Uri.TryCreate(
                        options.BaseUrl,
                        UriKind.Absolute,
                        out var endpoint) &&
                    endpoint.Scheme == Uri.UriSchemeHttps,
                "OpenRouter BaseUrl must be a valid HTTPS URL.")
            .ValidateOnStart();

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