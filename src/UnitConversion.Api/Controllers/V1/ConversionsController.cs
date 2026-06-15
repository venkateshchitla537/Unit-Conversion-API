using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Contracts.V1;
using UnitConversion.Api.Security;
using UnitConversion.Application.Features.Conversion.Commands.Convert;
using UnitConversion.Application.Features.Conversion.Queries.GetCategories;
using UnitConversion.Application.Features.Conversion.Queries.GetUnits;

namespace UnitConversion.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/conversions")]
[Produces("application/json")]
[Authorize(Policy = AuthPolicies.AuthenticatedClient)]
public sealed class ConversionsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ILogger<ConversionsController> _logger;

    public ConversionsController(ISender mediator, ILogger<ConversionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Converts a numeric value from one unit to another.
    /// </summary>
    /// <response code="200">Conversion succeeded.</response>
    /// <response code="400">Validation error or unsupported units.</response>
    /// <response code="429">Rate limit exceeded.</response>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConvertResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ConvertResponse>> Convert(
        [FromBody] ConvertRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        _logger.LogInformation(
            "Conversion request received: {Value} {From} -> {To}",
            request.Value, request.FromUnit, request.ToUnit);

        var result = await _mediator.Send(
            new ConvertCommand(request.Value, request.FromUnit, request.ToUnit),
            cancellationToken).ConfigureAwait(false);

        return Ok(new ConvertResponse(
            result.OriginalValue,
            result.ConvertedValue,
            result.FromUnit,
            result.ToUnit,
            result.Category));
    }

    /// <summary>
    /// Returns every supported category along with its units.
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyCollection<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CategoryResponse>>> GetCategories(
        CancellationToken cancellationToken)
    {
        var categories = await _mediator.Send(new GetCategoriesQuery(), cancellationToken).ConfigureAwait(false);

        var response = categories
            .Select(c => new CategoryResponse(
                c.Name,
                c.Units.Select(u => new UnitDto(u.Code, u.DisplayName, u.Category, u.Aliases)).ToList()))
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Returns all units, optionally filtered by category.
    /// </summary>
    [HttpGet("units")]
    [ProducesResponseType(typeof(IReadOnlyCollection<UnitDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<UnitDto>>> GetUnits(
        [FromQuery] string? category,
        CancellationToken cancellationToken)
    {
        var units = await _mediator.Send(new GetUnitsQuery(category), cancellationToken).ConfigureAwait(false);

        var response = units
            .Select(u => new UnitDto(u.Code, u.DisplayName, u.Category, u.Aliases))
            .ToList();

        return Ok(response);
    }
}
