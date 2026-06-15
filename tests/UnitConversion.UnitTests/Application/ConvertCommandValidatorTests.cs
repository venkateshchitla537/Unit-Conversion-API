using UnitConversion.Application.Features.Conversion.Commands.Convert;

namespace UnitConversion.UnitTests.Application;

public class ConvertCommandValidatorTests
{
    private readonly ConvertCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_ReturnsValid()
    {
        var result = _validator.Validate(new ConvertCommand(10, "m", "ft"));
        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("", "ft")]
    [InlineData("m", "")]
    [InlineData(null, "ft")]
    [InlineData("m", null)]
    public void Validate_MissingUnits_Fails(string? from, string? to)
    {
        var result = _validator.Validate(new ConvertCommand(1, from!, to!));
        result.IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Validate_NonFiniteValue_Fails(double value)
    {
        var result = _validator.Validate(new ConvertCommand(value, "m", "ft"));
        result.IsValid.ShouldBeFalse();
    }
}
