using System.ComponentModel;
public class AgentHttpTools
{
    private readonly HttpClient _httpClient;

    public AgentHttpTools(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    [Description("Fetches sample data from an external HTTP API.")]
    public async Task<string> GetExternalData()
    {
        var response = await _httpClient.GetAsync(
            "https://httpbin.org/get");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}