namespace PersonalFinance.Shared.DTOs.SavingsGoals;

/// <summary>
/// Changes a goal's name, target, description or date. The saved amount only changes through Contributions, and
/// Reached is derived from it.
/// </summary>
public class UpdateSavingsGoalRequestDto
{
    public string? Name { get; set; }
    public decimal? TargetAmount { get; set; }
    public string? Description { get; set; }
    public DateTime? TargetDate { get; set; }
}
