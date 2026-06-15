namespace UnitConversion.Domain.Abstractions;

/// <summary>
/// Represents the result of a conversion operation.
/// </summary>
/// <param name="OriginalValue">The original numeric value provided by the caller.</param>
/// <param name="ConvertedValue">The value after conversion to the target unit.</param>
/// <param name="FromUnit">The canonical source unit code.</param>
/// <param name="ToUnit">The canonical target unit code.</param>
/// <param name="Category">The conversion category (e.g. length, temperature).</param>
public readonly record struct ConversionResult(
    double OriginalValue,
    double ConvertedValue,
    string FromUnit,
    string ToUnit,
    string Category);
