using MediatR;
using Microsoft.Extensions.Logging;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Commands.Convert;

internal sealed class ConvertCommandHandler : IRequestHandler<ConvertCommand, ConversionResult>
{
    private readonly IConversionStrategyResolver _resolver;
    private readonly ILogger<ConvertCommandHandler> _logger;

    public ConvertCommandHandler(
        IConversionStrategyResolver resolver,
        ILogger<ConvertCommandHandler> logger)
    {
        _resolver = resolver;
        _logger = logger;
    }

    public Task<ConversionResult> Handle(ConvertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var fromUnit = _resolver.NormalizeUnit(request.FromUnit);
        var toUnit = _resolver.NormalizeUnit(request.ToUnit);

        var strategy = _resolver.Resolve(fromUnit, toUnit);

        var converted = strategy.Convert(request.Value, fromUnit, toUnit);

        _logger.LogDebug(
            "Converted {Value} {From} -> {Converted} {To} (category={Category})",
            request.Value, fromUnit, converted, toUnit, strategy.Category);

        return Task.FromResult(new ConversionResult(
            OriginalValue: request.Value,
            ConvertedValue: converted,
            FromUnit: fromUnit,
            ToUnit: toUnit,
            Category: strategy.Category));
    }
}
