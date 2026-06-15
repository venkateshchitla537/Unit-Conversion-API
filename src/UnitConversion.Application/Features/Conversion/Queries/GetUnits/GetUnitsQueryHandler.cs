using MediatR;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Queries.GetUnits;

internal sealed class GetUnitsQueryHandler : IRequestHandler<GetUnitsQuery, IReadOnlyCollection<UnitDescriptor>>
{
    private readonly IConversionStrategyResolver _resolver;

    public GetUnitsQueryHandler(IConversionStrategyResolver resolver)
    {
        _resolver = resolver;
    }

    public Task<IReadOnlyCollection<UnitDescriptor>> Handle(GetUnitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var units = string.IsNullOrWhiteSpace(request.Category)
            ? _resolver.GetAllUnits()
            : _resolver.GetUnits(request.Category);

        return Task.FromResult(units);
    }
}
