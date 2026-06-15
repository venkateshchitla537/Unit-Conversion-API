using UnitConversion.Domain.Abstractions;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Infrastructure.Strategies;

/// <summary>
/// Generic strategy for any category whose units relate linearly to a single base unit.
/// <para>
/// Conversion is performed as:
/// <c>base = value * fromFactor; result = base / toFactor;</c>
/// </para>
/// </summary>
public sealed class LinearConversionStrategy : IConversionStrategy
{
    private readonly IReadOnlyDictionary<string, double> _factors;
    private readonly HashSet<string> _supportedUnits;

    public LinearConversionStrategy(string category, IReadOnlyDictionary<string, double> factors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentNullException.ThrowIfNull(factors);

        if (factors.Count == 0)
        {
            throw new ArgumentException("At least one unit factor must be provided.", nameof(factors));
        }

        Category = category;
        _factors = factors;
        _supportedUnits = new HashSet<string>(factors.Keys, StringComparer.OrdinalIgnoreCase);
    }

    public string Category { get; }

    public IReadOnlyCollection<string> SupportedUnits => _supportedUnits;

    public bool CanConvert(string fromUnit, string toUnit)
        => _supportedUnits.Contains(fromUnit) && _supportedUnits.Contains(toUnit);

    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (!_factors.TryGetValue(fromUnit, out var fromFactor))
        {
            throw new UnitNotSupportedException(fromUnit);
        }

        if (!_factors.TryGetValue(toUnit, out var toFactor))
        {
            throw new UnitNotSupportedException(toUnit);
        }

        if (toFactor == 0)
        {
            throw new InvalidConversionInputException($"Conversion factor for '{toUnit}' must not be zero.");
        }

        var inBase = value * fromFactor;
        return inBase / toFactor;
    }
}
