using UnitConversion.Domain.Abstractions;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Infrastructure.Strategies;

/// <summary>
/// Strategy for affine (slope + offset) conversions. Used for categories such as temperature
/// where a simple multiplicative factor is not sufficient (e.g. Celsius ↔ Fahrenheit).
/// <para>
/// Conversion is performed in two steps:
/// 1. <c>base = value * fromSlope + fromOffset</c>
/// 2. <c>result = (base - toOffset) / toSlope</c>
/// </para>
/// </summary>
public sealed class AffineConversionStrategy : IConversionStrategy
{
    /// <summary>
    /// Slope and offset describing the affine relationship of a unit to the base unit.
    /// </summary>
    public readonly record struct Affine(double Slope, double Offset);

    private readonly IReadOnlyDictionary<string, Affine> _transforms;
    private readonly HashSet<string> _supportedUnits;

    public AffineConversionStrategy(string category, IReadOnlyDictionary<string, Affine> transforms)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentNullException.ThrowIfNull(transforms);

        if (transforms.Count == 0)
        {
            throw new ArgumentException("At least one unit transform must be provided.", nameof(transforms));
        }

        Category = category;
        _transforms = transforms;
        _supportedUnits = new HashSet<string>(transforms.Keys, StringComparer.OrdinalIgnoreCase);
    }

    public string Category { get; }

    public IReadOnlyCollection<string> SupportedUnits => _supportedUnits;

    public bool CanConvert(string fromUnit, string toUnit)
        => _supportedUnits.Contains(fromUnit) && _supportedUnits.Contains(toUnit);

    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (!_transforms.TryGetValue(fromUnit, out var from))
        {
            throw new UnitNotSupportedException(fromUnit);
        }

        if (!_transforms.TryGetValue(toUnit, out var to))
        {
            throw new UnitNotSupportedException(toUnit);
        }

        if (to.Slope == 0)
        {
            throw new InvalidConversionInputException($"Slope for '{toUnit}' must not be zero.");
        }

        var inBase = (value * from.Slope) + from.Offset;
        return (inBase - to.Offset) / to.Slope;
    }
}
