using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UnitConversion.Domain.Abstractions;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Configuration;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Infrastructure.Registry;

/// <summary>
/// Default implementation of <see cref="IConversionStrategyResolver"/> that builds an in-memory
/// catalogue from <see cref="UnitConversionOptions"/> on construction. Designed to be registered
/// as a singleton: the underlying state is immutable after construction and therefore thread-safe.
/// </summary>
public sealed class ConversionStrategyResolver : IConversionStrategyResolver
{
    private readonly Dictionary<string, IConversionStrategy> _strategiesByCategory;
    private readonly Dictionary<string, string> _aliasToCanonical;
    private readonly Dictionary<string, string> _unitToCategory;
    private readonly Dictionary<string, List<UnitDescriptor>> _unitsByCategory;
    private readonly List<UnitDescriptor> _allUnits;

    public ConversionStrategyResolver(
        IOptions<UnitConversionOptions> options,
        ILogger<ConversionStrategyResolver> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(logger);

        var value = options.Value
            ?? throw new InvalidOperationException("UnitConversion configuration is missing.");

        _strategiesByCategory = new Dictionary<string, IConversionStrategy>(StringComparer.OrdinalIgnoreCase);
        _aliasToCanonical = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        _unitToCategory = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        _unitsByCategory = new Dictionary<string, List<UnitDescriptor>>(StringComparer.OrdinalIgnoreCase);
        _allUnits = [];

        BuildLinearCategories(value.LinearCategories);
        BuildAffineCategories(value.AffineCategories);

        if (_strategiesByCategory.Count == 0)
        {
            throw new InvalidOperationException(
                "No conversion categories were configured. Populate the 'UnitConversion' section in configuration.");
        }

        logger.LogInformation(
            "Loaded {CategoryCount} conversion categories and {UnitCount} units.",
            _strategiesByCategory.Count, _allUnits.Count);
    }

    public IReadOnlyCollection<string> Categories => _strategiesByCategory.Keys;

    public IConversionStrategy Resolve(string fromUnit, string toUnit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fromUnit);
        ArgumentException.ThrowIfNullOrWhiteSpace(toUnit);

        if (!_unitToCategory.TryGetValue(fromUnit, out var fromCategory))
        {
            throw new UnitNotSupportedException(fromUnit);
        }

        if (!_unitToCategory.TryGetValue(toUnit, out var toCategory))
        {
            throw new UnitNotSupportedException(toUnit);
        }

        if (!string.Equals(fromCategory, toCategory, StringComparison.OrdinalIgnoreCase))
        {
            throw new IncompatibleUnitsException(fromUnit, toUnit, fromCategory, toCategory);
        }

        return _strategiesByCategory[fromCategory];
    }

    public string NormalizeUnit(string unit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unit);

        var trimmed = unit.Trim();
        if (_aliasToCanonical.TryGetValue(trimmed, out var canonical))
        {
            return canonical;
        }

        return trimmed;
    }

    public IReadOnlyCollection<UnitDescriptor> GetUnits(string category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);

        if (_unitsByCategory.TryGetValue(category, out var units))
        {
            return units.AsReadOnly();
        }

        return [];
    }

    public IReadOnlyCollection<UnitDescriptor> GetAllUnits() => _allUnits.AsReadOnly();

    private void BuildLinearCategories(IEnumerable<LinearCategoryOptions> categories)
    {
        foreach (var category in categories)
        {
            EnsureCategoryNotDuplicated(category.Name);

            var factors = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var descriptors = new List<UnitDescriptor>();

            foreach (var unit in category.Units)
            {
                AddUnit(category.Name, unit.Code, unit.DisplayName, unit.Aliases, descriptors);
                factors[unit.Code] = unit.Factor;
            }

            EnsureBaseUnitExists(category.Name, category.BaseUnit, factors.Keys);

            _strategiesByCategory[category.Name] = new LinearConversionStrategy(category.Name, factors);
            _unitsByCategory[category.Name] = descriptors;
        }
    }

    private void BuildAffineCategories(IEnumerable<AffineCategoryOptions> categories)
    {
        foreach (var category in categories)
        {
            EnsureCategoryNotDuplicated(category.Name);

            var transforms = new Dictionary<string, AffineConversionStrategy.Affine>(StringComparer.OrdinalIgnoreCase);
            var descriptors = new List<UnitDescriptor>();

            foreach (var unit in category.Units)
            {
                AddUnit(category.Name, unit.Code, unit.DisplayName, unit.Aliases, descriptors);
                transforms[unit.Code] = new AffineConversionStrategy.Affine(unit.Slope, unit.Offset);
            }

            EnsureBaseUnitExists(category.Name, category.BaseUnit, transforms.Keys);

            _strategiesByCategory[category.Name] = new AffineConversionStrategy(category.Name, transforms);
            _unitsByCategory[category.Name] = descriptors;
        }
    }

    private void AddUnit(
        string category,
        string code,
        string displayName,
        IReadOnlyCollection<string> aliases,
        List<UnitDescriptor> descriptors)
    {
        if (_unitToCategory.ContainsKey(code))
        {
            throw new InvalidOperationException(
                $"Duplicate unit code '{code}' detected. Unit codes must be globally unique.");
        }

        _unitToCategory[code] = category;
        _aliasToCanonical[code] = code;

        foreach (var alias in aliases)
        {
            if (string.IsNullOrWhiteSpace(alias))
            {
                continue;
            }

            if (_aliasToCanonical.TryGetValue(alias, out var existing) && !string.Equals(existing, code, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Alias '{alias}' is already mapped to unit '{existing}' and cannot be reused for '{code}'.");
            }

            _aliasToCanonical[alias] = code;
        }

        var descriptor = new UnitDescriptor(code, displayName, category, aliases);
        descriptors.Add(descriptor);
        _allUnits.Add(descriptor);
    }

    private void EnsureCategoryNotDuplicated(string name)
    {
        if (_strategiesByCategory.ContainsKey(name))
        {
            throw new InvalidOperationException(
                $"Category '{name}' is configured more than once. Category names must be unique.");
        }
    }

    private static void EnsureBaseUnitExists(string category, string baseUnit, IEnumerable<string> registered)
    {
        if (!registered.Contains(baseUnit, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Category '{category}' references a base unit '{baseUnit}' that is not registered in its units list.");
        }
    }
}
