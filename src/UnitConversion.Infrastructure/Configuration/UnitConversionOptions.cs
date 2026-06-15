using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Infrastructure.Configuration;

/// <summary>
/// Strongly-typed options bound from the <c>UnitConversion</c> configuration section.
/// Allows new units/categories to be added without code changes (configuration-as-data).
/// </summary>
public sealed class UnitConversionOptions
{
    public const string SectionName = "UnitConversion";

    /// <summary>
    /// Categories whose conversions are linear (factor-based) around a single base unit.
    /// Examples: length, mass, volume, time.
    /// </summary>
    [Required]
    public List<LinearCategoryOptions> LinearCategories { get; init; } = [];

    /// <summary>
    /// Categories whose units use affine (slope + offset) relationships to the base unit.
    /// Examples: temperature (Celsius/Fahrenheit/Kelvin).
    /// </summary>
    [Required]
    public List<AffineCategoryOptions> AffineCategories { get; init; } = [];
}

/// <summary>
/// A category whose units convert linearly via a multiplicative factor to the base unit.
/// </summary>
public sealed class LinearCategoryOptions
{
    [Required, MinLength(1)]
    public string Name { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public string BaseUnit { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public List<LinearUnitOptions> Units { get; init; } = [];
}

public sealed class LinearUnitOptions
{
    [Required, MinLength(1)]
    public string Code { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Multiplier such that: value_in_base = value * Factor.
    /// </summary>
    public double Factor { get; init; } = 1.0;

    public List<string> Aliases { get; init; } = [];
}

/// <summary>
/// A category whose units convert via affine transformation: <c>base = value * Slope + Offset</c>.
/// </summary>
public sealed class AffineCategoryOptions
{
    [Required, MinLength(1)]
    public string Name { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public string BaseUnit { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public List<AffineUnitOptions> Units { get; init; } = [];
}

public sealed class AffineUnitOptions
{
    [Required, MinLength(1)]
    public string Code { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public string DisplayName { get; init; } = string.Empty;

    public double Slope { get; init; } = 1.0;

    public double Offset { get; init; }

    public List<string> Aliases { get; init; } = [];
}
