using MediatR;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Queries.GetCategories;

internal sealed class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyCollection<CategoryDto>>
{
    private readonly IConversionStrategyResolver _resolver;

    public GetCategoriesQueryHandler(IConversionStrategyResolver resolver)
    {
        _resolver = resolver;
    }

    public Task<IReadOnlyCollection<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var result = _resolver.Categories
            .Select(c => new CategoryDto(c, _resolver.GetUnits(c)))
            .ToList()
            .AsReadOnly();

        return Task.FromResult<IReadOnlyCollection<CategoryDto>>(result);
    }
}
