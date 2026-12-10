namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A ranked filer's Public Float in one period.
/// </summary>
public sealed class SectorsRankedValueDto
{
    /// <summary>The filer's index in <see cref="SectorsSnapshotDto.Companies"/>.</summary>
    public int Company { get; set; }

    /// <summary>The filer's Public Float (US$): the market value of its shares held by non-affiliates.</summary>
    public decimal PublicFloat { get; set; }
}
