namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

/// <summary>
/// What the Account wrote, reacted to and joined in the Guild Hall (the Community Feature), and the name it did it under.
/// </summary>
public class DataExportCommunityDto
{
    /// <summary>The Account's Pseudonym; null if it has never opened the Guild Hall.</summary>
    public string? Pseudonym { get; set; }

    /// <summary>The Account's Strategies in every status, oldest first.</summary>
    public List<DataExportStrategyDto> Strategies { get; set; } = [];

    public List<DataExportCommentDto> Comments { get; set; } = [];

    /// <summary>The Reactions the Account gave to Strategies and Comments, oldest first.</summary>
    public List<DataExportReactionDto> Reactions { get; set; } = [];

    public List<DataExportPollVoteDto> PollVotes { get; set; } = [];

    /// <summary>The Challenges the Account joined, oldest membership first, each with its own Check-ins.</summary>
    public List<DataExportChallengeDto> Challenges { get; set; } = [];
}
