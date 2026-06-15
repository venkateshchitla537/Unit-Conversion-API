namespace UnitConversion.Api.Middleware;

/// <summary>
/// Adds a baseline of security-related response headers and removes the <c>Server</c>
/// header to reduce information disclosure. Values follow OWASP secure-headers guidance
/// for a JSON-only API (no inline scripts, no embedded frames).
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    // Strict CSP suitable for the JSON API surface.
    private const string _apiContentSecurityPolicy =
        "default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";

    // Relaxed CSP that allows the inline scripts/styles, data: images and CDN bundles
    // required by the OpenAPI documentation UIs (Swagger UI + Scalar).
    private const string _docsContentSecurityPolicy =
        "default-src 'self'; " +
        "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
        "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
        "img-src 'self' data: https://cdn.jsdelivr.net; " +
        "font-src 'self' data: https://fonts.gstatic.com; " +
        "connect-src 'self'; " +
        "frame-ancestors 'none'; base-uri 'self'";

    private static readonly string[] _docsPathPrefixes =
    [
        "/swagger",
        "/scalar",
        "/openapi",
    ];

    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var isDocsRequest = IsDocsRequest(context.Request.Path);

        context.Response.OnStarting(static state =>
        {
            var (ctx, docs) = ((HttpContext, bool))state;
            var headers = ctx.Response.Headers;

            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), microphone=(), payment=(), usb=()";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            headers["Cross-Origin-Resource-Policy"] = docs ? "cross-origin" : "same-origin";
            headers["Content-Security-Policy"] = docs ? _docsContentSecurityPolicy : _apiContentSecurityPolicy;

            // Information-disclosure hardening.
            headers.Remove("Server");
            headers.Remove("X-Powered-By");

            return Task.CompletedTask;
        }, (context, isDocsRequest));

        return _next(context);
    }

    private static bool IsDocsRequest(PathString path)
    {
        if (!path.HasValue)
        {
            return false;
        }

        foreach (var prefix in _docsPathPrefixes)
        {
            if (path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
