namespace PersonalFinance.Shared.DTOs.SavingsGoals;

/// <summary>
/// Adds or edits a Contribution. A null <see cref="Date"/> means today.
/// </summary>
public class SaveContributionRequestDto
{
    /// <summary>Signed, never zero: positive is a deposit, negative a withdrawal.</summary>
    public decimal Amount { get; set; }

    public DateOnly? Date { get; set; }

    public string? Note { get; set; }
}
