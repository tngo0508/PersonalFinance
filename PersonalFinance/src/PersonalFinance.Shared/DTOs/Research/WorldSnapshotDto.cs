namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The Research page's World dataset: per year, each country's stock-market capitalisation (World Bank WDI
/// <c>CM.MKT.LCAP.CD</c>) and that market cap as % of GDP (<c>NY.GDP.MKTP.CD</c>). Compact for the client: each
/// country is listed once in <see cref="Countries"/> and referred to by its index. A value the World Bank does not have
/// is absent, never zero.
/// </summary>
public sealed class WorldSnapshotDto : IResearchSnapshotDto<WorldPeriodDto>
{
    /// <summary>The date the World Bank last updated the market-cap series ("Data as of" on the page).</summary>
    public DateOnly AsOf { get; set; }

    /// <summary>The years with any market cap, oldest first, e.g. <c>1975</c> to <c>2025</c>; <see cref="Values"/> follows this order.</summary>
    public List<string> Periods { get; set; } = [];

    /// <summary>Every country with a market cap in any year, in ISO numeric order.</summary>
    public List<WorldCountryDto> Countries { get; set; } = [];

    /// <summary>One entry per year, in the order of <see cref="Periods"/>.</summary>
    public List<WorldPeriodDto> Values { get; set; } = [];
}
