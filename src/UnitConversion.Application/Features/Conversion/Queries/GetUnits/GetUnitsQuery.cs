using MediatR;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Queries.GetUnits;

/// <summary>
/// Query returning all registered units, optionally filtered by category.
/// </summary>
public sealed record GetUnitsQuery(string? Category) : IRequest<IReadOnlyCollection<UnitDescriptor>>;
