namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's Sectors dataset: per year, the largest SEC filers by Public Float, grouped as SEC industry
/// office, then SIC industry, then company, with the rest summed into "Other" per industry. Compact for the client:
/// each office, industry and company is listed once and referred to by its index in <see cref="Offices"/>,
/// <see cref="Industries"/> or <see cref="Companies"/>.
/// </summary>
public sealed class SectorsSnapshotDto : IResearchSnapshotDto<SectorsPeriodDto>
{
    /// <summary>The date the source data is as of ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>The period labels, oldest first, e.g. <c>2011</c> to <c>2025</c>; <see cref="Values"/> follows this order.</summary>
    public List<string> Periods { get; set; } = [];

    /// <summary>
    /// The SEC industry offices, e.g. <c>Technology</c>, in SEC office-number order, with <c>Unassigned</c> last.
    /// </summary>
    public List<string> Offices { get; set; } = [];

    /// <summary>The SIC industries, each within one office, in office order and then SIC code order.</summary>
    public List<SectorsIndustryDto> Industries { get; set; } = [];

    /// <summary>Every company ranked in any period, in CIK order.</summary>
    public List<SectorsCompanyDto> Companies { get; set; } = [];

    /// <summary>One entry per period, in the order of <see cref="Periods"/>.</summary>
    public List<SectorsPeriodDto> Values { get; set; } = [];
}
