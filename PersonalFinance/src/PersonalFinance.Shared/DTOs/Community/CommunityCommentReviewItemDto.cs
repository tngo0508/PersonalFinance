namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Comment in the Admin moderation list, newest first, with what it replies to. Authors are Pseudonyms only.
/// </summary>
public sealed class CommunityCommentReviewItemDto
{
    public int Id { get; set; }

    /// <summary>The author's Pseudonym, or null once the author is a Former member.</summary>
    public string? AuthorPseudonym { get; set; }

    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>Whether an Admin has hidden it.</summary>
    public bool IsHidden { get; set; }

    /// <summary>The title of the Strategy it replies to, if it is on a Strategy.</summary>
    public string? StrategyTitle { get; set; }

    /// <summary>The question of the Poll it replies to, if it is on a Poll.</summary>
    public string? PollQuestion { get; set; }

    /// <summary>Whether its text holds a money amount by <c>MoneyAmountRule</c>.</summary>
    public bool HasAmount { get; set; }
}
