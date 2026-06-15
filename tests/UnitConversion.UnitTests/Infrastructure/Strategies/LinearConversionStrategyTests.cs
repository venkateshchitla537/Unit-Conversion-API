using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.UnitTests.Infrastructure.Strategies;

public class LinearConversionStrategyTests
{
    private static LinearConversionStrategy CreateLengthStrategy() =>
        new("length", new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["m"]  = 1.0,
            ["km"] = 1000.0,
            ["cm"] = 0.01,
            ["mi"] = 1609.344,
            ["ft"] = 0.3048,
        });

    [Theory]
    [InlineData(1, "km", "m", 1000)]
    [InlineData(100, "cm", "m", 1)]
    [InlineData(1, "mi", "km", 1.609344)]
    [InlineData(0, "m", "ft", 0)]
    [InlineData(-3, "m", "cm", -300)]
    public void Convert_ReturnsExpectedValue(double value, string from, string to, double expected)
    {
        var strategy = CreateLengthStrategy();

        var actual = strategy.Convert(value, from, to);

        actual.ShouldBe(expected, tolerance: 1e-9);
    }

    [Fact]
    public void Convert_SameUnit_ReturnsInput()
    {
        var strategy = CreateLengthStrategy();
        strategy.Convert(42.5, "m", "m").ShouldBe(42.5);
    }

    [Fact]
    public void Convert_UnknownFromUnit_Throws()
    {
        var strategy = CreateLengthStrategy();
        Should.Throw<UnitNotSupportedException>(() => strategy.Convert(1, "parsec", "m"));
    }

    [Fact]
    public void Convert_UnknownToUnit_Throws()
    {
        var strategy = CreateLengthStrategy();
        Should.Throw<UnitNotSupportedException>(() => strategy.Convert(1, "m", "parsec"));
    }

    [Fact]
    public void CanConvert_KnownUnits_ReturnsTrue()
    {
        CreateLengthStrategy().CanConvert("m", "ft").ShouldBeTrue();
    }

    [Fact]
    public void CanConvert_UnknownUnit_ReturnsFalse()
    {
        CreateLengthStrategy().CanConvert("m", "kg").ShouldBeFalse();
    }

    [Fact]
    public void Constructor_EmptyFactors_Throws()
    {
        Should.Throw<ArgumentException>(() =>
            new LinearConversionStrategy("length", new Dictionary<string, double>()));
    }

    [Fact]
    public void Constructor_NullCategory_Throws()
    {
        Should.Throw<ArgumentException>(() =>
            new LinearConversionStrategy(" ", new Dictionary<string, double> { ["m"] = 1 }));
    }
}
