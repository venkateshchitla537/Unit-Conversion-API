namespace UnitConversion.Domain.Exceptions;

/// <summary>
/// Thrown when a requested unit code is not registered.
/// </summary>
public sealed class UnitNotSupportedException : ConversionException
{
    public UnitNotSupportedException(string unit)
        : base($"Unit '{unit}' is not supported.")
    {
        Unit = unit;
    }

    public string Unit { get; }
}
