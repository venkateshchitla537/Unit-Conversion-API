using System.Globalization;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using Serilog;
using UnitConversion.Api.Health;
using UnitConversion.Api.Middleware;
using UnitConversion.Api.OpenApi;
using UnitConversion.Api.Resilience;
using UnitConversion.Api.Security;
using UnitConversion.Application;
using UnitConversion.Application.Features.Conversion.Commands.Convert;
using UnitConversion.Infrastructure;

namespace UnitConversion.Api;

/// <summary>
/// Application entry point. Kept partial so that the integration test
/// host (<c>WebApplicationFactory&lt;Program&gt;</c>) can reference it.
/// </summary>
public partial class Program
{
    private static readonly string[] _readyTag = new[] { "ready" };

    public static async Task Main(string[] args)
    {
        // Bootstrap logger – replaced once configuration is loaded.
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting UnitConversion.Api host");

            var builder = WebApplication.CreateBuilder(args);

            ConfigureHost(builder);
            ConfigureServices(builder);

            var app = builder.Build();
            ConfigurePipeline(app);

            await app.RunAsync().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not HostAbortedException)
        {
            Log.Fatal(ex, "Host terminated unexpectedly");
            throw;
        }
        finally
        {
            await Log.CloseAndFlushAsync().ConfigureAwait(false);
        }
    }

    private static void ConfigureHost(WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext();
        });
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services.AddApplication();
        services.AddInfrastructure(configuration);

        // Plug the circuit-breaker behavior in AFTER MediatR / Application registration so it sits
        // around all conversion commands.
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(CircuitBreakerBehavior<,>));

        services.AddApiRateLimiting(configuration);
        services.AddApiResiliencePipeline(configuration);
        services.AddApiSecurity(configuration);

        // Cap request body size + reject oversized JSON early.
        var maxBodyBytes = (configuration.GetSection(SecurityOptions.SectionName)
            .Get<SecurityOptions>()?.MaxRequestBodyKilobytes ?? 64) * 1024L;
        services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = maxBodyBytes);
        services.Configure<Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions>(o =>
        {
            o.Limits.MaxRequestBodySize = maxBodyBytes;
            o.AddServerHeader = false;
        });

        services.Configure<ForwardedHeadersOptions>(o =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            o.KnownIPNetworks.Clear();
            o.KnownProxies.Clear();
        });

        services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(365);
        });

        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Extensions.TryAdd("traceId",
                    System.Diagnostics.Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier);
            };
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = false;
            });

        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader("X-Api-Version"));
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<ApiKeySecuritySchemeTransformer>();
        });

        services.AddHealthChecks()
            .AddCheck<ConversionRegistryHealthCheck>(
                name: "conversion-registry",
                tags: _readyTag);
    }

    private static void ConfigurePipeline(WebApplication app)
    {
        app.UseForwardedHeaders();

        app.UseSerilogRequestLogging(options =>
        {
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("RemoteIP", httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");
                diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
                diagnosticContext.Set("ClientName", httpContext.User?.Identity?.Name ?? "anonymous");
            };
        });

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.UseMiddleware<CorrelationIdMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.WithTitle("Unit Conversion API")
                       .WithTheme(ScalarTheme.BluePlanet);
            });

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "Unit Conversion API v1");
                options.RoutePrefix = "swagger";
                options.DocumentTitle = "Unit Conversion API - Swagger UI";
            });
        }

        if (!app.Environment.IsEnvironment("Testing"))
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.UseRouting();
        app.UseCors(SecurityServiceCollectionExtensions.CorsPolicyName);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers()
            .RequireRateLimiting(ResilienceServiceCollectionExtensions.ConversionPolicy);

        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
        });
        app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = _ => false,
        });
    }
}
