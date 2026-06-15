using Microsoft.Extensions.Diagnostics.HealthChecks;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Api.Health;

/// <summary>
/// Health check that verifies the conversion strategy registry has been loaded
/// and at least one category is available. Acts as an early-warning signal that
/// configuration is missing or malformed.
/// </summary>
public sealed class ConversionRegistryHealthCheck : IHealthCheck
{
    private readonly IConversionStrategyResolver _resolver;

    public ConversionRegistryHealthCheck(IConversionStrategyResolver resolver)
    {
        _resolver = resolver;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var categoryCount = _resolver.Categories.Count;
        var unitCount = _resolver.GetAllUnits().Count;

        if (categoryCount == 0 || unitCount == 0)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Conversion registry is empty."));
        }

        var data = new Dictionary<string, object>
        {
            ["categories"] = categoryCount,
            ["units"] = unitCount,
        };

        return Task.FromResult(HealthCheckResult.Healthy(
            $"Registry contains {categoryCount} categories and {unitCount} units.",
            data));
    }
}
