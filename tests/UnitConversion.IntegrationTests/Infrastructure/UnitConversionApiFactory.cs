using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using UnitConversion.Api;

namespace UnitConversion.IntegrationTests.Infrastructure;

/// <summary>
/// Custom <see cref="WebApplicationFactory{TEntryPoint}"/> that boots the API in the
/// <c>Testing</c> environment and forces a known configuration so test runs are deterministic.
/// </summary>
public sealed class UnitConversionApiFactory : WebApplicationFactory<Program>
{
    /// <summary>API key registered for tests that need to authenticate as a valid client.</summary>
    public const string TestApiKey = "integration-test-key";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RateLimiting:PermitLimit"] = "10000",
                ["RateLimiting:WindowSeconds"] = "60",
                ["RateLimiting:QueueLimit"] = "0",
                ["RateLimiting:SegmentsPerWindow"] = "6",

                ["CircuitBreaker:FailureRatio"] = "0.99",
                ["CircuitBreaker:MinimumThroughput"] = "1000",
                ["CircuitBreaker:SamplingDurationSeconds"] = "30",
                ["CircuitBreaker:BreakDurationSeconds"] = "5",

                ["Security:RequireAuthentication"] = "true",
                ["Security:MaxRequestBodyKilobytes"] = "64",
                ["Security:ApiKey:Enabled"] = "true",
                [$"Security:ApiKey:Keys:{TestApiKey}"] = "integration-tests",
                ["Security:Jwt:Enabled"] = "false",
            });
        });
    }
}

/// <summary>
/// Convenience extension methods for tests that need an authenticated HTTP client.
/// </summary>
public static class HttpClientExtensions
{
    public static HttpClient WithApiKey(this HttpClient client, string apiKey = UnitConversionApiFactory.TestApiKey)
    {
        ArgumentNullException.ThrowIfNull(client);
        client.DefaultRequestHeaders.Remove("X-Api-Key");
        client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        return client;
    }
}

