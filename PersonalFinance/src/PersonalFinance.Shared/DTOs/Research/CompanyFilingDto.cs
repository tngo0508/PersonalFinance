namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One SEC filing listed on a Company Profile.
/// </summary>
public sealed class CompanyFilingDto
{
    /// <summary>The form type, e.g. <c>10-K</c> or <c>8-K</c>.</summary>
    public string Form { get; set; } = string.Empty;

    /// <summary>The date the filing was made.</summary>
    public DateOnly FiledOn { get; set; }

    /// <summary>The period the filing reports on, or null when it has none.</summary>
    public DateOnly? ReportedOn { get; set; }

    /// <summary>The filing's index page on EDGAR.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>For an 8-K, the events it reports in plain words, e.g. <c>Results of operations</c>; otherwise empty.</summary>
    public List<string> Events { get; set; } = [];
}
