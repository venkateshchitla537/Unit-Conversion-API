using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Api.Resilience;

/// <summary>
/// Strongly-typed options for the fixed-window rate limiter applied to the conversion endpoints.
/// </summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    [Range(1, int.MaxValue)]
    public int PermitLimit { get; init; } = 100;

    [Range(1, 3600)]
    public int WindowSeconds { get; init; } = 60;

    [Range(0, int.MaxValue)]
    public int QueueLimit { get; init; } = 10;

    [Range(1, 60)]
    public int SegmentsPerWindow { get; init; } = 6;
}

/// <summary>
/// Strongly-typed options for the circuit breaker that wraps the conversion pipeline.
/// </summary>
public sealed class CircuitBreakerOptions
{
    public const string SectionName = "CircuitBreaker";

    [Range(0.0, 1.0)]
    public double FailureRatio { get; init; } = 0.5;

    [Range(1, int.MaxValue)]
    public int MinimumThroughput { get; init; } = 20;

    [Range(1, 3600)]
    public int SamplingDurationSeconds { get; init; } = 30;

    [Range(1, 3600)]
    public int BreakDurationSeconds { get; init; } = 15;
}
