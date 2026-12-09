namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A SIC industry of the search index.
/// </summary>
public sealed class ResearchSearchIndustryDto
{
    /// <summary>The SIC description for display, e.g. <c>Semiconductors &amp; Related Devices</c>.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The name of the industry's SEC industry office, e.g. <c>Technology</c>.</summary>
    public string Office { get; set; } = string.Empty;
}
