namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// A company in the Sectors dataset.
/// </summary>
public sealed class SectorsCompanyDto
{
    /// <summary>The SEC Central Index Key of the filer.</summary>
    public long Cik { get; set; }

    /// <summary>The filer's name for display: SEC's name, title-cased when SEC has it in capitals.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The filer's first ticker, or null when it has none.</summary>
    public string? Ticker { get; set; }

    /// <summary>The filer's industry: its index in <see cref="SectorsSnapshotDto.Industries"/>.</summary>
    public int Industry { get; set; }
}
