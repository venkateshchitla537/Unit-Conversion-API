using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Configuration;
using UnitConversion.Infrastructure.Registry;

namespace UnitConversion.UnitTests.Infrastructure.Registry;

public class ConversionStrategyResolverTests
{
    private static ConversionStrategyResolver CreateResolver(UnitConversionOptions? options = null)
    {
        options ??= new UnitConversionOptions
        {
            LinearCategories =
            [
                new LinearCategoryOptions
                {
                    Name = "length",
                    BaseUnit = "m",
                    Units =
                    [
                        new LinearUnitOptions { Code = "m",  DisplayName = "Meter", Factor = 1, Aliases = ["meter", "meters"] },
                        new LinearUnitOptions { Code = "km", DisplayName = "Kilometer", Factor = 1000, Aliases = ["kilometer"] },
                        new LinearUnitOptions { Code = "ft", DisplayName = "Foot", Factor = 0.3048, Aliases = ["foot", "feet"] },
                    ],
                },
                new LinearCategoryOptions
                {
                    Name = "mass",
                    BaseUnit = "kg",
                    Units =
                    [
                        new LinearUnitOptions { Code = "kg", DisplayName = "Kilogram", Factor = 1, Aliases = [] },
                        new LinearUnitOptions { Code = "g",  DisplayName = "Gram", Factor = 0.001, Aliases = [] },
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
                        new AffineUnitOptions { Code = "k", DisplayName = "Kelvin", Slope = 1, Offset = 0, Aliases = [] },
                        new AffineUnitOptions { Code = "c", DisplayName = "Celsius", Slope = 1, Offset = 273.15, Aliases = ["celsius"] },
                    ],
                },
            ],
        };

        return new ConversionStrategyResolver(Options.Create(options), NullLogger<ConversionStrategyResolver>.Instance);
    }

    [Fact]
    public void Resolve_SameCategory_ReturnsStrategy()
    {
        var resolver = CreateResolver();
        resolver.Resolve("m", "ft").Category.ShouldBe("length");
    }

    [Fact]
    public void Resolve_IncompatibleCategories_Throws()
    {
        var resolver = CreateResolver();
        Should.Throw<IncompatibleUnitsException>(() => resolver.Resolve("m", "kg"));
    }

    [Fact]
    public void Resolve_UnknownUnit_Throws()
    {
        var resolver = CreateResolver();
        Should.Throw<UnitNotSupportedException>(() => resolver.Resolve("m", "smoot"));
    }

    [Theory]
    [InlineData("meters", "m")]
    [InlineData("METER", "m")]
    [InlineData("feet", "ft")]
    [InlineData("celsius", "c")]
    public void NormalizeUnit_ResolvesAliasToCanonical(string input, string expected)
    {
        var resolver = CreateResolver();
        resolver.NormalizeUnit(input).ShouldBe(expected);
    }

    [Fact]
    public void NormalizeUnit_UnknownInput_ReturnsTrimmedOriginal()
    {
        var resolver = CreateResolver();
        resolver.NormalizeUnit("  parsec  ").ShouldBe("parsec");
    }

    [Fact]
    public void Categories_ContainsAllConfiguredCategories()
    {
        var resolver = CreateResolver();
        resolver.Categories.ShouldBe(["length", "mass", "temperature"], ignoreOrder: true);
    }

    [Fact]
    public void GetUnits_ForLength_ReturnsExpectedCount()
    {
        var resolver = CreateResolver();
        resolver.GetUnits("length").Count.ShouldBe(3);
    }

    [Fact]
    public void GetUnits_UnknownCategory_ReturnsEmpty()
    {
        var resolver = CreateResolver();
        resolver.GetUnits("currency").ShouldBeEmpty();
    }

    [Fact]
    public void GetAllUnits_ReturnsEveryRegisteredUnit()
    {
        var resolver = CreateResolver();
        resolver.GetAllUnits().Count.ShouldBe(7);
    }

    [Fact]
    public void Constructor_DuplicateUnitCode_Throws()
    {
        var options = new UnitConversionOptions
        {
            LinearCategories =
            [
                new LinearCategoryOptions
                {
                    Name = "length",
                    BaseUnit = "m",
                    Units = [new LinearUnitOptions { Code = "m", DisplayName = "Meter", Factor = 1 }],
                },
                new LinearCategoryOptions
                {
                    Name = "mass",
                    BaseUnit = "m",
                    Units = [new LinearUnitOptions { Code = "m", DisplayName = "Mega", Factor = 1 }],
                },
            ],
        };

        Should.Throw<InvalidOperationException>(() => CreateResolver(options));
    }

    [Fact]
    public void Constructor_BaseUnitMissing_Throws()
    {
        var options = new UnitConversionOptions
        {
            LinearCategories =
            [
                new LinearCategoryOptions
                {
                    Name = "length",
                    BaseUnit = "yard",
                    Units = [new LinearUnitOptions { Code = "m", DisplayName = "Meter", Factor = 1 }],
                },
            ],
        };

        Should.Throw<InvalidOperationException>(() => CreateResolver(options));
    }

    [Fact]
    public void Constructor_EmptyConfiguration_Throws()
    {
        var options = new UnitConversionOptions();
        Should.Throw<InvalidOperationException>(() => CreateResolver(options));
    }
}
