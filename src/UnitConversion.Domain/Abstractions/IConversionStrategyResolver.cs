namespace UnitConversion.Domain.Abstractions;

/// <summary>
/// Resolves the appropriate <see cref="IConversionStrategy"/> for a given pair of units.
/// Also exposes unit/category metadata for discovery endpoints.
/// </summary>
public interface IConversionStrategyResolver
{
    /// <summary>
    /// Resolves a strategy capable of converting <paramref name="fromUnit"/> to <paramref name="toUnit"/>.
    /// </summary>
    /// <param name="fromUnit">Source unit code or alias.</param>
    /// <param name="toUnit">Target unit code or alias.</param>
    /// <returns>The matching strategy.</returns>
    /// <exception cref="Exceptions.UnitNotSupportedException">If one of the units is unknown.</exception>
    /// <exception cref="Exceptions.IncompatibleUnitsException">If the units belong to different categories.</exception>
    IConversionStrategy Resolve(string fromUnit, string toUnit);

    /// <summary>
    /// Normalises a user-supplied unit code/alias to its canonical form.
    /// </summary>
    string NormalizeUnit(string unit);

    /// <summary>
    /// All known categories.
    /// </summary>
    IReadOnlyCollection<string> Categories { get; }

    /// <summary>
    /// All unit descriptors for a given category.
    /// </summary>
    IReadOnlyCollection<UnitDescriptor> GetUnits(string category);

    /// <summary>
    /// All unit descriptors across every category.
    /// </summary>
    IReadOnlyCollection<UnitDescriptor> GetAllUnits();
}
