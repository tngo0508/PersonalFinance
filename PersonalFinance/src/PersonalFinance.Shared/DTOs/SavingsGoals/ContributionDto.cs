using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.SavingsGoals;

/// <summary>
/// One dated movement of money into (positive) or out of (negative) a Savings Goal.
/// </summary>
public class ContributionDto
{
    public int Id { get; set; }
    public int SavingsGoalId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string? Note { get; set; }
    public ContributionKind Kind { get; set; }
}
