namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One period of the Sectors dataset: the ranked largest filers, and the rest summed per industry and in total.
/// </summary>
public sealed class SectorsPeriodDto
{
    /// <summary>The period label, e.g. <c>2025</c>.</summary>
    public string Period { get; set; } = string.Empty;

    /// <summary>The largest filers by Public Float, largest first.</summary>
    public List<SectorsRankedValueDto> Ranked { get; set; } = [];

    /// <summary>
    /// The filers not in <see cref="Ranked"/>, summed per industry (the sunburst's "Other" slices), in industry order.
    /// </summary>
    public List<SectorsOtherValueDto> Other { get; set; } = [];

    /// <summary>The summed Public Float (US$) of every filer not in <see cref="Ranked"/>.</summary>
    public decimal RestTotal { get; set; }

    /// <summary>How many filers <see cref="RestTotal"/> sums.</summary>
    public int RestCount { get; set; }
}
