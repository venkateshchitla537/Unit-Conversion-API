namespace UnitConversion.Domain.Abstractions;

/// <summary>
/// Marker interface for unit-of-measure categories (e.g. Length, Temperature, Mass).
/// </summary>
public interface IUnitCategory
{
    /// <summary>
    /// Canonical, case-insensitive name of the category (e.g. "length").
    /// </summary>
    string Name { get; }
}
