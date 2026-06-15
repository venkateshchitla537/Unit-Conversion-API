using Polly;
using Polly.CircuitBreaker;
using Polly.Registry;

namespace UnitConversion.Api.Resilience;

/// <summary>
/// Names of <see cref="ResiliencePipelineProvider{TKey}"/> entries used by the API.
/// </summary>
public static class ResiliencePipelines
{
    public const string Conversion = "conversion";
}

/// <summary>
/// MediatR pipeline behavior that wraps every <c>ConvertCommand</c> in a circuit breaker,
/// so persistent downstream failures fail fast instead of overloading the system.
/// </summary>
public sealed class CircuitBreakerBehavior<TRequest, TResponse>
    : MediatR.IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ResiliencePipeline _pipeline;
    private readonly ILogger<CircuitBreakerBehavior<TRequest, TResponse>> _logger;

    public CircuitBreakerBehavior(
        ResiliencePipelineProvider<string> provider,
        ILogger<CircuitBreakerBehavior<TRequest, TResponse>> logger)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _pipeline = provider.GetPipeline(ResiliencePipelines.Conversion);
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        MediatR.RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        try
        {
            return await _pipeline.ExecuteAsync(
                async _ => await next().ConfigureAwait(false),
                cancellationToken).ConfigureAwait(false);
        }
        catch (BrokenCircuitException ex)
        {
            _logger.LogError(ex, "Circuit breaker open – rejecting {RequestName}", typeof(TRequest).Name);
            throw;
        }
    }
}
