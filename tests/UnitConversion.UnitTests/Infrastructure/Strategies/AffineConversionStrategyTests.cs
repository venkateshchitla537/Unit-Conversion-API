using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.UnitTests.Infrastructure.Strategies;

public class AffineConversionStrategyTests
{
    private static AffineConversionStrategy CreateTemperatureStrategy() =>
        new("temperature", new Dictionary<string, AffineConversionStrategy.Affine>(StringComparer.OrdinalIgnoreCase)
        {
            ["k"] = new(1.0, 0.0),
            ["c"] = new(1.0, 273.15),
            ["f"] = new(5.0 / 9.0, 459.67 * 5.0 / 9.0),
            ["r"] = new(5.0 / 9.0, 0.0),
        });

    [Theory]
    [InlineData(0, "c", "k", 273.15)]
    [InlineData(100, "c", "f", 212)]
    [InlineData(32, "f", "c", 0)]
    [InlineData(-40, "c", "f", -40)]
    [InlineData(0, "k", "c", -273.15)]
    [InlineData(491.67, "r", "f", 32)]
    public void Convert_ProducesExpected(double value, string from, string to, double expected)
    {
        var strategy = CreateTemperatureStrategy();
        strategy.Convert(value, from, to).ShouldBe(expected, tolerance: 1e-6);
    }

    [Fact]
    public void Convert_SameUnit_ReturnsInput()
    {
        var strategy = CreateTemperatureStrategy();
        strategy.Convert(123.456, "f", "f").ShouldBe(123.456, tolerance: 1e-9);
    }
}
