namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One stored Research dataset's freshness.
/// </summary>
public sealed class ResearchDatasetStatusDto
{
    /// <summary>The dataset's name, e.g. <c>macro</c>.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>The date the source data is as of.</summary>
    public DateOnly SourceAsOf { get; set; }

    /// <summary>When the Research refresh job last built the dataset (UTC).</summary>
    public DateTime BuiltAt { get; set; }
}
