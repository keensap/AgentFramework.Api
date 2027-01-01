
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace AgentFramework.OpenRouter.Client;

public sealed class OpenRouterClientFactory
{
    private readonly OpenRouterOptions _options;
    private readonly Uri _endpoint;

    public OpenRouterClientFactory(
        IOptions<OpenRouterOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options.Value;

        if (!Uri.TryCreate(
                _options.BaseUrl,
                UriKind.Absolute,
                out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException(
                "OpenRouter BaseUrl must be a valid HTTPS URL.");
        }

        _endpoint = endpoint;
    }

    public ChatClient CreateChatClient()
    {
        var clientOptions = new OpenAIClientOptions
        {
            Endpoint = _endpoint
        };

        var client = new OpenAIClient(
            new System.ClientModel.ApiKeyCredential(_options.ApiKey),
            clientOptions);

        return client.GetChatClient(_options.Model);
    }
}