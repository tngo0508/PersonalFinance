namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A SIC industry within one SEC industry office.
/// </summary>
public sealed class SectorsIndustryDto
{
    /// <summary>The SIC code, e.g. <c>3674</c>, or null for filers SEC has not classified.</summary>
    public string? SicCode { get; set; }

    /// <summary>The SIC description for display, e.g. <c>Semiconductors &amp; Related Devices</c>.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The industry's office: its index in <see cref="SectorsSnapshotDto.Offices"/>.</summary>
    public int Office { get; set; }

    /// <summary>
    /// Whether the industry, and so each of its companies and its "Other" slice, is lit by the "Technology (incl. chip
    /// makers)" highlight: its office is Technology, or its SIC code is 3570-3579 (computer and office equipment) or
    /// 3670-3679 (electronic components and semiconductors, where SEC files NVIDIA and Broadcom under Manufacturing).
    /// </summary>
    public bool Technology { get; set; }
}
