
using OpenAI;
using OpenAI.Chat;

namespace AgentFramework.OpenRouter.Client;

public sealed class OpenRouterOptions
{
    public required string ApiKey { get; init; }

    public required string BaseUrl { get; init; }

    public required string Model { get; init; }
}

public sealed class OpenRouterClientFactory
{
    private readonly OpenRouterOptions _options;

    public OpenRouterClientFactory(OpenRouterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new ArgumentException("API key is required.");

        if (!Uri.TryCreate(
                options.BaseUrl,
                UriKind.Absolute,
                out var endpoint))
        {
            throw new ArgumentException("Invalid OpenRouter BaseUrl.");
        }

        if (string.IsNullOrWhiteSpace(options.Model))
            throw new ArgumentException("Model is required.");

        _options = options;
        _endpoint = endpoint;
    }

    private readonly Uri _endpoint;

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
