namespace UnitConversion.Domain.Exceptions;

/// <summary>
/// Base class for all domain-level exceptions raised by the conversion engine.
/// </summary>
public abstract class ConversionException : Exception
{
    protected ConversionException(string message)
        : base(message)
    {
    }

    protected ConversionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
