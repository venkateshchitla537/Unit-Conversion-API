using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using UnitConversion.Application.Features.Conversion.Commands.Convert;
using UnitConversion.Domain.Abstractions;
using UnitConversion.Infrastructure.Configuration;
using UnitConversion.Infrastructure.Registry;

namespace UnitConversion.UnitTests.Application;

public class ConvertCommandHandlerTests
{
    private static ConversionStrategyResolver CreateRealResolver()
    {
        var options = new UnitConversionOptions
        {
            LinearCategories =
            [
                new LinearCategoryOptions
                {
                    Name = "length",
                    BaseUnit = "m",
                    Units =
                    [
                        new LinearUnitOptions { Code = "m", DisplayName = "Meter", Factor = 1 },
                        new LinearUnitOptions { Code = "ft", DisplayName = "Foot", Factor = 0.3048, Aliases = ["foot", "feet"] },
                    ],
                },
            ],
            AffineCategories =
            [
                new AffineCategoryOptions
                {
                    Name = "temperature",
                    BaseUnit = "k",
                    Units =
                    [
                        new AffineUnitOptions { Code = "k", DisplayName = "Kelvin", Slope = 1, Offset = 0 },
                        new AffineUnitOptions { Code = "c", DisplayName = "Celsius", Slope = 1, Offset = 273.15 },
                    ],
                },
            ],
        };

        return new ConversionStrategyResolver(Options.Create(options), NullLogger<ConversionStrategyResolver>.Instance);
    }

    [Fact]
    public async Task Handle_LengthConversion_ReturnsExpectedResult()
    {
        var handler = new ConvertCommandHandler(CreateRealResolver(), NullLogger<ConvertCommandHandler>.Instance);

        var result = await handler.Handle(new ConvertCommand(1, "m", "ft"), CancellationToken.None);

        result.ConvertedValue.ShouldBe(3.28083989501, tolerance: 1e-9);
        result.Category.ShouldBe("length");
        result.FromUnit.ShouldBe("m");
        result.ToUnit.ShouldBe("ft");
    }

    [Fact]
    public async Task Handle_NormalisesAliasesBeforeResolving()
    {
        var handler = new ConvertCommandHandler(CreateRealResolver(), NullLogger<ConvertCommandHandler>.Instance);

        var result = await handler.Handle(new ConvertCommand(1, "feet", "m"), CancellationToken.None);

        result.FromUnit.ShouldBe("ft");
        result.ToUnit.ShouldBe("m");
        result.ConvertedValue.ShouldBe(0.3048, tolerance: 1e-9);
    }

    [Fact]
    public async Task Handle_TemperatureConversion_ReturnsExpectedResult()
    {
        var handler = new ConvertCommandHandler(CreateRealResolver(), NullLogger<ConvertCommandHandler>.Instance);

        var result = await handler.Handle(new ConvertCommand(0, "c", "k"), CancellationToken.None);

        result.ConvertedValue.ShouldBe(273.15, tolerance: 1e-9);
        result.Category.ShouldBe("temperature");
    }

    [Fact]
    public async Task Handle_DelegatesToResolverAndStrategy()
    {
        var strategy = Substitute.For<IConversionStrategy>();
        strategy.Category.Returns("length");
        strategy.Convert(2, "m", "ft").Returns(6.56168);

        var resolver = Substitute.For<IConversionStrategyResolver>();
        resolver.NormalizeUnit("m").Returns("m");
        resolver.NormalizeUnit("ft").Returns("ft");
        resolver.Resolve("m", "ft").Returns(strategy);

        var handler = new ConvertCommandHandler(resolver, NullLogger<ConvertCommandHandler>.Instance);

        var result = await handler.Handle(new ConvertCommand(2, "m", "ft"), CancellationToken.None);

        result.ConvertedValue.ShouldBe(6.56168);
        strategy.Received(1).Convert(2, "m", "ft");
    }
}
