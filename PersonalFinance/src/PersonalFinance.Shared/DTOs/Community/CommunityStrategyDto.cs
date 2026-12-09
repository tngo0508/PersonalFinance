using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// A Strategy on the board, as the viewing Account sees it: an Approved one, or one of the viewer's own in any status.
/// Authors are Pseudonyms only (ADR 0018).
/// </summary>
public sealed class CommunityStrategyDto
{
    public int Id { get; set; }

    /// <summary>The author's Pseudonym, or null once the author is a Former member (purged, ADR 0005).</summary>
    public string? AuthorPseudonym { get; set; }

    /// <summary>Whether the viewing Account wrote it, so the page can show a re-rolled Pseudonym on it at once.</summary>
    public bool IsOwn { get; set; }

    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Tried { get; set; } = string.Empty;
    public string Happened { get; set; } = string.Empty;
    public string Keeping { get; set; } = string.Empty;

    /// <summary>Pending or Rejected only on the viewer's own Strategies; everyone else's are Approved.</summary>
    public CommunityStrategyStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    /// <summary>How many Accounts found it Helpful.</summary>
    public int HelpfulCount { get; set; }

    /// <summary>How many Accounts are Cheering its author on.</summary>
    public int CheeringCount { get; set; }

    /// <summary>Whether the viewer reacted Helpful.</summary>
    public bool HelpfulByViewer { get; set; }

    /// <summary>Whether the viewer reacted Cheering you on.</summary>
    public bool CheeringByViewer { get; set; }

    /// <summary>Its shown Comments, oldest first; always empty while it is not Approved.</summary>
    public List<CommunityCommentDto> Comments { get; set; } = new();
}
