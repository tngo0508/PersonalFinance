namespace PersonalFinance.Shared.DTOs.SavingsGoals;

public class SaveContributionResponseDto
{
    public bool Success { get; set; }

    /// <summary>The Contribution saved; null when a balance correction found no difference to record.</summary>
    public int? Id { get; set; }
}
