namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>The Priority Tree before a submit: the whole tree, nothing highlighted.</summary>
public class PriorityTreeDiagramDto
{
    public int TreeVersion { get; set; }

    /// <summary>The current Priority Tree, which Web draws unhighlighted.</summary>
    public PriorityTreeDto Tree { get; set; } = new();

    /// <summary>The thresholds the tree decides on, so the page shows the follow-up questions they call for.</summary>
    public PriorityTreeThresholdsDto Thresholds { get; set; } = new();
}
