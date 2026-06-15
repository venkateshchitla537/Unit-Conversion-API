namespace UnitConversion.Domain.Exceptions;

/// <summary>
/// Thrown when two units belong to different categories and cannot be converted between each other.
/// </summary>
public sealed class IncompatibleUnitsException : ConversionException
{
    public IncompatibleUnitsException(string fromUnit, string toUnit, string fromCategory, string toCategory)
        : base($"Cannot convert from '{fromUnit}' ({fromCategory}) to '{toUnit}' ({toCategory}). Units belong to different categories.")
    {
        FromUnit = fromUnit;
        ToUnit = toUnit;
        FromCategory = fromCategory;
        ToCategory = toCategory;
    }

    public string FromUnit { get; }
    public string ToUnit { get; }
    public string FromCategory { get; }
    public string ToCategory { get; }
}
