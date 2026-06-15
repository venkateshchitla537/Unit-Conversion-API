using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UnitConversion.Domain.Abstractions;
using UnitConversion.Infrastructure.Configuration;
using UnitConversion.Infrastructure.Registry;

namespace UnitConversion.Infrastructure;

/// <summary>
/// Extension methods for registering Infrastructure-layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers configuration-driven conversion strategies and the resolver.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<UnitConversionOptions>()
            .Bind(configuration.GetSection(UnitConversionOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IConversionStrategyResolver, ConversionStrategyResolver>();

        return services;
    }
}
