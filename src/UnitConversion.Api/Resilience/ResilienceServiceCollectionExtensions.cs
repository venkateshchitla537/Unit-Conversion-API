using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Polly;
using Polly.CircuitBreaker;

namespace UnitConversion.Api.Resilience;

/// <summary>
/// Extension methods that register the API's rate-limiter and Polly v8 resilience pipeline.
/// </summary>
public static class ResilienceServiceCollectionExtensions
{
    public const string ConversionPolicy = "conversion";

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<RateLimitingOptions>()
            .Bind(configuration.GetSection(RateLimitingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = static async (ctx, token) =>
            {
                ctx.HttpContext.Response.Headers["Retry-After"] = "60";

                var logger = ctx.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("RateLimiter");

                logger.LogWarning(
                    "Rate limit triggered for {RemoteIp} on {Path}",
                    ctx.HttpContext.Connection.RemoteIpAddress, ctx.HttpContext.Request.Path);

                await ctx.HttpContext.Response.WriteAsync(
                    "Too many requests. Please retry later.", token).ConfigureAwait(false);
            };

            options.AddPolicy(ConversionPolicy, httpContext =>
            {
                var opts = httpContext.RequestServices
                    .GetRequiredService<Microsoft.Extensions.Options.IOptions<RateLimitingOptions>>().Value;

                var partitionKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous";

                return RateLimitPartition.GetSlidingWindowLimiter(partitionKey, _ => new SlidingWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = opts.PermitLimit,
                    QueueLimit = opts.QueueLimit,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    Window = TimeSpan.FromSeconds(opts.WindowSeconds),
                    SegmentsPerWindow = opts.SegmentsPerWindow,
                });
            });
        });

        return services;
    }

    public static IServiceCollection AddApiResiliencePipeline(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<CircuitBreakerOptions>()
            .Bind(configuration.GetSection(CircuitBreakerOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddResiliencePipeline(ResiliencePipelines.Conversion, (builder, ctx) =>
        {
            var opts = ctx.ServiceProvider
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<CircuitBreakerOptions>>().Value;

            builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                FailureRatio = opts.FailureRatio,
                MinimumThroughput = opts.MinimumThroughput,
                SamplingDuration = TimeSpan.FromSeconds(opts.SamplingDurationSeconds),
                BreakDuration = TimeSpan.FromSeconds(opts.BreakDurationSeconds),
                ShouldHandle = new PredicateBuilder()
                    .Handle<Exception>(ex => ex is not FluentValidation.ValidationException
                                              and not Domain.Exceptions.ConversionException
                                              and not OperationCanceledException),
            });
        });

        return services;
    }
}
