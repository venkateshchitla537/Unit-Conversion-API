using MediatR;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Commands.Convert;

/// <summary>
/// Command requesting a single unit conversion.
/// </summary>
public sealed record ConvertCommand(double Value, string FromUnit, string ToUnit) : IRequest<ConversionResult>;
