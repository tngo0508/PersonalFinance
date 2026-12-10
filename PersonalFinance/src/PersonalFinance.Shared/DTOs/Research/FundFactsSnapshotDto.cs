namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's fund facts dataset: each Tracked Fund's net assets, from its latest Form N-PORT report, and its
/// expense ratio, from the XBRL of its latest tailored shareholder report (Form N-CSR or N-CSRS). A fund that files no
/// such report with XBRL (SPY, a unit investment trust) has no expense ratio here.
/// </summary>
public sealed class FundFactsSnapshotDto
{
    /// <summary>The latest date any fact is as of ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>Each Tracked Fund, in the configured order.</summary>
    public List<FundFactsDto> Funds { get; set; } = [];
}
