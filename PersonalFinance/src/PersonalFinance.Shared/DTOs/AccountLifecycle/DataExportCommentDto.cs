namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportCommentDto
{
    public string Text { get; set; } = string.Empty;

    /// <summary>The poll the comment was posted on, if any.</summary>
    public int? PollId { get; set; }

    /// <summary>The Strategy the comment was posted on, if any.</summary>
    public int? StrategyId { get; set; }

    /// <summary>Whether an Admin has hidden it from the Guild Hall.</summary>
    public bool IsHidden { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
