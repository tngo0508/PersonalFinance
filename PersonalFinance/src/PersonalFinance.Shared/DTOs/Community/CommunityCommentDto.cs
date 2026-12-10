namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Comment on a Strategy or a Poll, as the viewing Account sees it. Authors are Pseudonyms only: no Community DTO
/// carries a display name or email (ADR 0018). A Comment carries no Reaction counts, only whether the viewer reacted,
/// so replies never become a popularity contest.
/// </summary>
public sealed class CommunityCommentDto
{
    public int Id { get; set; }

    /// <summary>The author's Pseudonym, or null once the author is a Former member (purged, ADR 0005).</summary>
    public string? AuthorPseudonym { get; set; }

    /// <summary>Whether the viewing Account wrote it, so the page can show a re-rolled Pseudonym on it at once.</summary>
    public bool IsOwn { get; set; }

    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>Whether the viewer reacted Helpful.</summary>
    public bool HelpfulByViewer { get; set; }

    /// <summary>Whether the viewer reacted Cheering you on.</summary>
    public bool CheeringByViewer { get; set; }

    public int? PollId { get; set; }
    public int? StrategyId { get; set; }
}
