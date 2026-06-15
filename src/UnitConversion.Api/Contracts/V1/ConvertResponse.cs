namespace UnitConversion.Api.Contracts.V1;

/// <summary>
/// Response model for a successful conversion.
/// </summary>
public sealed record ConvertResponse(
    double OriginalValue,
    double ConvertedValue,
    string FromUnit,
    string ToUnit,
    string Category);
