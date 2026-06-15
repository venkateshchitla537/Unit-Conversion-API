using System.Diagnostics;

namespace UnitConversion.Api.Middleware;

/// <summary>
/// Ensures every request carries a correlation id. If the inbound request includes
/// an <c>X-Correlation-ID</c> header it is honoured; otherwise a new id is generated.
/// The id is added to the response headers and pushed into the <see cref="Serilog.Context.LogContext"/>
/// so it appears on every structured log line for the request.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-ID";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var headerValue)
                            && !string.IsNullOrWhiteSpace(headerValue)
            ? headerValue.ToString()
            : Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");

        context.Response.Headers[HeaderName] = correlationId;
        context.Items[HeaderName] = correlationId;

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context).ConfigureAwait(false);
        }
    }
}
