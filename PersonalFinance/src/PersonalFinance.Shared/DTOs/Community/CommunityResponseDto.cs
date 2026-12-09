namespace PersonalFinance.Shared.DTOs.Community;

/// <summary>
/// Full Guild Hall response DTO: the viewer's Pseudonym, the polls, the board's Strategies, each with its Comments,
/// and the Challenges.
/// </summary>
public sealed class CommunityResponseDto
{
    /// <summary>The viewing Account's Pseudonym, created on its first visit.</summary>
    public string Pseudonym { get; set; } = string.Empty;

    public List<CommunityPollDto> ActivePolls { get; set; } = new();

    /// <summary>
    /// The board: the viewer's own Pending and Rejected Strategies first, then Approved ones, newest first, in the
    /// requested category if one was given.
    /// </summary>
    public List<CommunityStrategyDto> Strategies { get; set; } = new();

    /// <summary>The Challenges running or about to start, running ones first.</summary>
    public List<CommunityChallengeDto> Challenges { get; set; } = new();
}
