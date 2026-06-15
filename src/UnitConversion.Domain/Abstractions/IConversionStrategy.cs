namespace UnitConversion.Domain.Abstractions;

/// <summary>
/// Strategy contract for converting a value from one unit to another within a single category.
/// Implementations are pluggable (strategy pattern) so that new categories can be added
/// without modifying existing code (Open/Closed Principle).
/// </summary>
public interface IConversionStrategy
{
    /// <summary>
    /// The category name this strategy handles (case-insensitive).
    /// </summary>
    string Category { get; }

    /// <summary>
    /// All unit codes (e.g. "m", "ft") this strategy can handle.
    /// </summary>
    IReadOnlyCollection<string> SupportedUnits { get; }

    /// <summary>
    /// True if this strategy can convert the given pair of units.
    /// </summary>
    bool CanConvert(string fromUnit, string toUnit);

    /// <summary>
    /// Performs the actual conversion. Implementations are expected to be pure / stateless / thread-safe.
    /// </summary>
    /// <param name="value">The numeric value to convert.</param>
    /// <param name="fromUnit">Source unit code.</param>
    /// <param name="toUnit">Target unit code.</param>
    /// <returns>The converted value.</returns>
    double Convert(double value, string fromUnit, string toUnit);
}
