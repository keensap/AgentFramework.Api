using System.ComponentModel.DataAnnotations;

namespace AgentFramework.OpenRouter.Client;

public sealed class OpenRouterOptions
{
    public const string SectionName = "OpenRouter";

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string Model { get; set; } = string.Empty;
}
