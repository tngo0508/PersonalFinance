namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// An option of a Poll. Results are a rounded share only, never a count (ADR 0018).
/// </summary>
public sealed class CommunityPollOptionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Its share of the votes as a whole percentage, the shares adding up to 100 once anyone voted; null until the
    /// viewing Account has voted, so results never sway a vote.
    /// </summary>
    public int? Percentage { get; set; }
}
