namespace UnitConversion.Domain.Exceptions;

/// <summary>
/// Thrown when conversion input is invalid (e.g. NaN, infinity, value out of physical range).
/// </summary>
public sealed class InvalidConversionInputException : ConversionException
{
    public InvalidConversionInputException(string message)
        : base(message)
    {
    }
}
