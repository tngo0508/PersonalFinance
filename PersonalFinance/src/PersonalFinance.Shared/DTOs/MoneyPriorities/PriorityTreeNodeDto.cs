using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>One node of a Priority Tree.</summary>
public class PriorityTreeNodeDto
{
    /// <summary>The stable node id, e.g. <c>Q1</c> or <c>L5</c>.</summary>
    public string Id { get; set; } = string.Empty;

    public PriorityNodeKind Kind { get; set; }

    /// <summary>The authored English wording.</summary>
    public string Label { get; set; } = string.Empty;
}
