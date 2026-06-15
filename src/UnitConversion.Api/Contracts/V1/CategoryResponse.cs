namespace UnitConversion.Api.Contracts.V1;

public sealed record UnitDto(
    string Code,
    string DisplayName,
    string Category,
    IReadOnlyCollection<string> Aliases);

public sealed record CategoryResponse(string Name, IReadOnlyCollection<UnitDto> Units);
