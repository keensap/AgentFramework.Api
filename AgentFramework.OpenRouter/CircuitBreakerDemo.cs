
using Polly;
using Polly.CircuitBreaker;

public static class CircuitBreakerDemo
{
    public static async Task RunAsync()
    {
        var pipeline = new ResiliencePipelineBuilder()
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                FailureRatio = 0.5,
                MinimumThroughput = 3,
                SamplingDuration = TimeSpan.FromSeconds(10),
                BreakDuration = TimeSpan.FromSeconds(5),
                ShouldHandle = new PredicateBuilder()
                    .Handle<InvalidOperationException>()
            })
            .Build();

        for (int i = 1; i <= 5; i++)
        {
            try
            {
                await pipeline.ExecuteAsync((cancellationToken) =>
                {
                    Console.WriteLine($"Operation {i}: failing...");
                    throw new InvalidOperationException("Simulated failure");
                });
            }
            catch (BrokenCircuitException)
            {
                Console.WriteLine($"Operation {i}: circuit is OPEN.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine($"Operation {i}: operation failed.");
            }
        }

        Console.WriteLine("\nWaiting for circuit recovery...");
        await Task.Delay(TimeSpan.FromSeconds(6));

        try
        {
            await pipeline.ExecuteAsync((cancellationToken) =>
            {
                Console.WriteLine("Recovery probe: executing...");
                return ValueTask.CompletedTask;
            });

            Console.WriteLine("Recovery probe: succeeded.");
        }
        catch (BrokenCircuitException)
        {
            Console.WriteLine("Circuit is still OPEN.");
        }
    }
}
