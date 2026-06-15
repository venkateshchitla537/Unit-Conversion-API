using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Api.Security;

/// <summary>
/// Top-level security options bound from the <c>Security</c> configuration section.
/// Allows operators to toggle each authentication scheme on/off and configure trusted
/// origins / hosts without code changes.
/// </summary>
public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    /// <summary>
    /// When false, authentication is bypassed entirely. Intended for local development only;
    /// the application logs a prominent warning on startup if this is set in non-Development
    /// environments.
    /// </summary>
    public bool RequireAuthentication { get; init; } = true;

    /// <summary>Configuration for the JWT bearer authentication scheme.</summary>
    public JwtOptions Jwt { get; init; } = new();

    /// <summary>Configuration for the API key authentication scheme.</summary>
    public ApiKeyOptions ApiKey { get; init; } = new();

    /// <summary>CORS configuration. Empty <see cref="AllowedOrigins"/> means CORS is disabled.</summary>
    public CorsOptions Cors { get; init; } = new();

    /// <summary>Trusted forwarded-host values (used by <c>UseForwardedHeaders</c> behind a proxy).</summary>
    public List<string> KnownProxies { get; init; } = [];

    /// <summary>Maximum allowed JSON body size for POST endpoints, in kilobytes.</summary>
    [Range(1, 10_240)]
    public int MaxRequestBodyKilobytes { get; init; } = 64;
}

public sealed class JwtOptions
{
    public bool Enabled { get; init; }
    public string Authority { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;

    /// <summary>
    /// Symmetric signing key used in test/development only. Production deployments
    /// should rely on <see cref="Authority"/> + JWKs discovery.
    /// </summary>
    public string? SigningKey { get; init; }

    public bool RequireHttpsMetadata { get; init; } = true;
}

public sealed class ApiKeyOptions
{
    public const string HeaderName = "X-Api-Key";

    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Map of API key value -> friendly client name. The friendly name is used as the
    /// authenticated principal's <c>Name</c> claim and surfaces in logs.
    /// </summary>
    public Dictionary<string, string> Keys { get; init; } = new(StringComparer.Ordinal);
}

public sealed class CorsOptions
{
    public List<string> AllowedOrigins { get; init; } = [];
    public List<string> AllowedMethods { get; init; } = ["GET", "POST", "OPTIONS"];
    public List<string> AllowedHeaders { get; init; } = ["Content-Type", "Authorization", ApiKeyOptions.HeaderName, "X-Correlation-ID", "X-Api-Version"];
    public bool AllowCredentials { get; init; }
}
