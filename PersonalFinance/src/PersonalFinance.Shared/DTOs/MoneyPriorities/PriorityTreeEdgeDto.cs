namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>One edge of a Priority Tree, from a question to the node an answer leads to.</summary>
public class PriorityTreeEdgeDto
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;

    /// <summary>The authored English answer (<c>Yes</c>, <c>Under 3 years</c>), or null for the start edge.</summary>
    public string? Label { get; set; }
}
