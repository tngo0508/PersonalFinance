namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A span of months the Performance chart shades, with its label.
/// </summary>
public sealed class MacroPeriodDto
{
    /// <summary>The first day of the first month.</summary>
    public DateOnly Start { get; set; }

    /// <summary>The first day of the last month (inclusive).</summary>
    public DateOnly End { get; set; }

    /// <summary>The band's label, e.g. "Fed rate rises" or "2020 recession".</summary>
    public string Label { get; set; } = string.Empty;
}
