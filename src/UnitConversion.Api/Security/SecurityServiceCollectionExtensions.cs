using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace UnitConversion.Api.Security;

/// <summary>
/// Extension methods that wire up authentication, authorization and CORS based on
/// <see cref="SecurityOptions"/>. Designed so that the security stack can be entirely
/// configuration-driven and toggled per environment without code changes.
/// </summary>
public static class SecurityServiceCollectionExtensions
{
    public const string CorsPolicyName = "ConfiguredCors";

    public static IServiceCollection AddApiSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddOptions<SecurityOptions>()
            .Bind(configuration.GetSection(SecurityOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var security = configuration
            .GetSection(SecurityOptions.SectionName)
            .Get<SecurityOptions>() ?? new SecurityOptions();

        var authBuilder = services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AuthSchemes.ApiKeyOrJwt;
                options.DefaultChallengeScheme = AuthSchemes.ApiKeyOrJwt;
            });

        if (security.ApiKey.Enabled)
        {
            authBuilder.AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
                AuthSchemes.ApiKey, _ => { });
        }

        if (security.Jwt.Enabled)
        {
            authBuilder.AddJwtBearer(AuthSchemes.Jwt, options =>
            {
                options.RequireHttpsMetadata = security.Jwt.RequireHttpsMetadata;

                if (!string.IsNullOrWhiteSpace(security.Jwt.Authority))
                {
                    options.Authority = security.Jwt.Authority;
                }

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = !string.IsNullOrWhiteSpace(security.Jwt.Issuer),
                    ValidIssuer = security.Jwt.Issuer,
                    ValidateAudience = !string.IsNullOrWhiteSpace(security.Jwt.Audience),
                    ValidAudience = security.Jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(2),
                    IssuerSigningKey = !string.IsNullOrWhiteSpace(security.Jwt.SigningKey)
                        ? new SymmetricSecurityKey(Encoding.UTF8.GetBytes(security.Jwt.SigningKey))
                        : null,
                };
            });
        }

        // Composite scheme that tries API key first, then JWT.
        authBuilder.AddPolicyScheme(AuthSchemes.ApiKeyOrJwt, AuthSchemes.ApiKeyOrJwt, options =>
        {
            options.ForwardDefaultSelector = context =>
            {
                if (context.Request.Headers.ContainsKey(ApiKeyOptions.HeaderName) && security.ApiKey.Enabled)
                {
                    return AuthSchemes.ApiKey;
                }

                if (security.Jwt.Enabled)
                {
                    return AuthSchemes.Jwt;
                }

                return security.ApiKey.Enabled ? AuthSchemes.ApiKey : AuthSchemes.Jwt;
            };
        });

        services.AddAuthorization(options =>
        {
            var policyBuilder = new AuthorizationPolicyBuilder();

            if (security.RequireAuthentication)
            {
                var schemes = new List<string>();
                if (security.ApiKey.Enabled) { schemes.Add(AuthSchemes.ApiKey); }
                if (security.Jwt.Enabled) { schemes.Add(AuthSchemes.Jwt); }

                if (schemes.Count == 0)
                {
                    // Safety net: if auth is required but nothing is enabled, fail closed.
                    policyBuilder.RequireAssertion(_ => false);
                }
                else
                {
                    policyBuilder
                        .AddAuthenticationSchemes([.. schemes])
                        .RequireAuthenticatedUser();
                }
            }
            else
            {
                policyBuilder.RequireAssertion(_ => true);
            }

            options.AddPolicy(AuthPolicies.AuthenticatedClient, policyBuilder.Build());
        });

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, builder =>
            {
                if (security.Cors.AllowedOrigins.Count == 0)
                {
                    // No origins configured -> deny cross-origin requests by default.
                    builder.DisallowCredentials();
                    return;
                }

                builder
                    .WithOrigins([.. security.Cors.AllowedOrigins])
                    .WithMethods([.. security.Cors.AllowedMethods])
                    .WithHeaders([.. security.Cors.AllowedHeaders])
                    .WithExposedHeaders("X-Correlation-ID", "Retry-After");

                if (security.Cors.AllowCredentials)
                {
                    builder.AllowCredentials();
                }
                else
                {
                    builder.DisallowCredentials();
                }
            });
        });

        return services;
    }
}
