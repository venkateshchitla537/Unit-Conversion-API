using System.ComponentModel.DataAnnotations;

namespace UnitConversion.Api.Contracts.V1;

/// <summary>
/// Payload for <c>POST /api/v1/conversions/convert</c>.
/// </summary>
public sealed class ConvertRequest
{
    /// <summary>The numeric value to convert.</summary>
    /// <example>100</example>
    [Required]
    public double Value { get; init; }

    /// <summary>Source unit code or alias (case-insensitive).</summary>
    /// <example>c</example>
    [Required]
    [StringLength(32, MinimumLength = 1)]
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>Target unit code or alias (case-insensitive).</summary>
    /// <example>f</example>
    [Required]
    [StringLength(32, MinimumLength = 1)]
    public string ToUnit { get; init; } = string.Empty;
}
