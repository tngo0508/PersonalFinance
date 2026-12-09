namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The filers of one industry outside the ranked largest, summed for one period.
/// </summary>
public sealed class SectorsOtherValueDto
{
    /// <summary>The industry's index in <see cref="SectorsSnapshotDto.Industries"/>.</summary>
    public int Industry { get; set; }

    /// <summary>The summed Public Float (US$) of the industry's filers outside the ranked largest.</summary>
    public decimal PublicFloat { get; set; }

    /// <summary>How many filers <see cref="PublicFloat"/> sums.</summary>
    public int Count { get; set; }
}
