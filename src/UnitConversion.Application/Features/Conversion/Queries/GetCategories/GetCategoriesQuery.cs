using MediatR;
using UnitConversion.Domain.Abstractions;

namespace UnitConversion.Application.Features.Conversion.Queries.GetCategories;

/// <summary>
/// Query returning every supported conversion category along with its registered units.
/// </summary>
public sealed record GetCategoriesQuery : IRequest<IReadOnlyCollection<CategoryDto>>;

/// <summary>
/// Read model for a single category.
/// </summary>
public sealed record CategoryDto(string Name, IReadOnlyCollection<UnitDescriptor> Units);
