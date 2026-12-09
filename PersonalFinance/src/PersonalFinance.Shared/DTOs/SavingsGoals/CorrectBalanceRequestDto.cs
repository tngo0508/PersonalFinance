namespace PersonalFinance.Shared.DTOs.SavingsGoals;

/// <summary>
/// Sets a goal's saved amount to the figure the user's bank shows, recorded as an Adjustment of the difference.
/// </summary>
public class CorrectBalanceRequestDto
{
    /// <summary>The new saved amount, zero or more.</summary>
    public decimal Balance { get; set; }
}
