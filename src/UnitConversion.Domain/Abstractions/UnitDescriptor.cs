namespace UnitConversion.Domain.Abstractions;

/// <summary>
/// Read-only metadata for a single unit of measurement.
/// </summary>
/// <param name="Code">Canonical, case-insensitive code (e.g. "m", "ft", "kg").</param>
/// <param name="DisplayName">Human-friendly name (e.g. "Meter").</param>
/// <param name="Category">Category this unit belongs to (e.g. "length").</param>
/// <param name="Aliases">Alternative codes accepted as input (e.g. "meters", "metre").</param>
public sealed record UnitDescriptor(
    string Code,
    string DisplayName,
    string Category,
    IReadOnlyCollection<string> Aliases);
