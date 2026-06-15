using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Api.Middleware;

/// <summary>
/// Maps domain and validation exceptions to RFC 7807 <see cref="ProblemDetails"/> responses.
/// Registered via <c>app.UseExceptionHandler()</c> + <c>AddExceptionHandler&lt;GlobalExceptionHandler&gt;()</c>.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var (statusCode, title, type) = Map(exception);

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Request failed with {StatusCode}: {Message}",
                statusCode, exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Type = type,
            Detail = exception.Message,
            Instance = httpContext.Request.Path,
        };

        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            problem.Extensions["errors"] = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
        }

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        }).ConfigureAwait(false);
    }

    private static (int StatusCode, string Title, string Type) Map(Exception exception) => exception switch
    {
        ValidationException => (StatusCodes.Status400BadRequest, "Validation failed", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        UnitNotSupportedException => (StatusCodes.Status400BadRequest, "Unit not supported", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        IncompatibleUnitsException => (StatusCodes.Status400BadRequest, "Incompatible units", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        InvalidConversionInputException => (StatusCodes.Status400BadRequest, "Invalid conversion input", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        ArgumentException => (StatusCodes.Status400BadRequest, "Bad request", "https://tools.ietf.org/html/rfc9110#section-15.5.1"),
        OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "Request cancelled", "about:blank"),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", "https://tools.ietf.org/html/rfc9110#section-15.6.1"),
    };
}
