using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace UnitConversion.Api.Security;

/// <summary>
/// Authentication handler that validates an API key supplied via the
/// <c>X-Api-Key</c> request header against the values configured in
/// <see cref="ApiKeyOptions.Keys"/>.
/// </summary>
public sealed class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly IOptionsMonitor<SecurityOptions> _securityOptions;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptionsMonitor<SecurityOptions> securityOptions)
        : base(options, logger, encoder)
    {
        _securityOptions = securityOptions;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var apiKeyOptions = _securityOptions.CurrentValue.ApiKey;

        if (!apiKeyOptions.Enabled)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        if (!Request.Headers.TryGetValue(ApiKeyOptions.HeaderName, out var headerValue) ||
            string.IsNullOrWhiteSpace(headerValue))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var providedKey = headerValue.ToString();

        if (!apiKeyOptions.Keys.TryGetValue(providedKey, out var clientName))
        {
            Logger.LogWarning("Rejected request with invalid API key from {RemoteIp}",
                Context.Connection.RemoteIpAddress);
            return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, clientName),
            new Claim(ClaimTypes.NameIdentifier, clientName),
            new Claim("auth_scheme", AuthSchemes.ApiKey),
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        Logger.LogDebug("Authenticated client {ClientName} via API key", clientName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers["WWW-Authenticate"] = $"ApiKey realm=\"{ApiKeyOptions.HeaderName}\"";
        return base.HandleChallengeAsync(properties);
    }
}

/// <summary>Marker options type for the API key authentication scheme.</summary>
public sealed class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
}
