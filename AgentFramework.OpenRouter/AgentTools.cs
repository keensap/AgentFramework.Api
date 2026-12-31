
using System.ComponentModel;

public static class AgentTools
{
    [Description("Gets the current weather for a specified city.")]
    public static string GetWeather([Description("The name of the city.")] string city)
    {
        Console.WriteLine($"[Tool executed] GetWeather called for: {city}");

        return city.ToLowerInvariant() switch
        {
            "karachi" => "Karachi: 29°C, partly cloudy.",
            "lahore" => "Lahore: 22°C, sunny.",
            "islamabad" => "Islamabad: 18°C, cloudy.",
            _ => $"{city}: 25°C, clear skies (sample data)."
        };
    }


    [Description("Converts an amount from one currency to another using sample exchange rates.")]
    public static string ConvertCurrency(
        [Description("The currency to convert from, e.g. USD.")] string fromCurrency,
        [Description("The currency to convert to, e.g. PKR.")] string toCurrency,
        [Description("The amount to convert.")] decimal amount)
    {
        const decimal usdToPkr = 280m;
        const decimal usdToEur = 0.85m;

        var from = fromCurrency.ToUpperInvariant();
        var to = toCurrency.ToUpperInvariant();

        decimal result;

        if (from == to)
            result = amount;
        else if (from == "USD" && to == "PKR")
            result = amount * usdToPkr;
        else if (from == "PKR" && to == "USD")
            result = amount / usdToPkr;
        else if (from == "USD" && to == "EUR")
            result = amount * usdToEur;
        else if (from == "EUR" && to == "USD")
            result = amount / usdToEur;
        else
            return $"Conversion from {from} to {to} is not supported.";

        Console.WriteLine(
            $"[Tool executed] ConvertCurrency: {amount} {from} -> {to}");

        return $"{amount:N2} {from} = {result:N2} {to} (sample exchange rate)";
    }


    [Description("Simulates a transient service failure with automatic retries.")]
    public static async Task<string> SimulateFailure()
    {
        const int maxAttempts = 3;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                Console.WriteLine($"[Tool] Attempt {attempt}");

                if (attempt < maxAttempts)
                {
                    throw new InvalidOperationException(
                        "Simulated temporary service failure.");
                }

                Console.WriteLine("[Tool] Service recovered!");

                return "Service operation succeeded after 3 attempts.";
            }
            catch (InvalidOperationException ex) when (attempt < maxAttempts)
            {
                var delay = TimeSpan.FromSeconds(
                    Math.Pow(2, attempt - 1));

                Console.WriteLine(
                    $"[Retry] {ex.Message}. Retrying in {delay.TotalSeconds}s");

                await Task.Delay(delay);
            }
        }

        return "ERROR: Service operation failed after all retry attempts.";
    }

}
