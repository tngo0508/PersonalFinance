namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// What each stored Research dataset was built from and when, without the datasets themselves.
/// </summary>
public sealed class ResearchStatusDto
{
    /// <summary>One entry per stored dataset, ordered by dataset name; empty when nothing has loaded.</summary>
    public List<ResearchDatasetStatusDto> Datasets { get; set; } = [];
}
