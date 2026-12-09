namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>A Reaction the Account gave: its kind, and the Strategy or the Comment it was given to.</summary>
public class DataExportReactionDto
{
    /// <summary>Helpful or CheeringYouOn.</summary>
    public string Kind { get; set; } = string.Empty;

    public int? StrategyId { get; set; }

    public int? CommentId { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
