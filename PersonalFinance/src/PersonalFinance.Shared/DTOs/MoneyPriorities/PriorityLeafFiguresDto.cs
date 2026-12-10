namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// The dollar figures for a leaf. Exactly the sections the leaf shows are set: <see cref="Debt"/> for L1,
/// <see cref="EmergencyFund"/> for L2, <see cref="EmployerMatch"/> for L3, <see cref="Scenarios"/> (with
/// <see cref="HorizonYears"/> and <see cref="TotalContributed"/>) for L4 to L7, and <see cref="RetirementSplit"/> for L6.
/// </summary>
public class PriorityLeafFiguresDto
{
    public string LeafId { get; set; } = string.Empty;
    public PriorityDebtFiguresDto? Debt { get; set; }
    public PriorityEmergencyFundFiguresDto? EmergencyFund { get; set; }
    public PriorityEmployerMatchFiguresDto? EmployerMatch { get; set; }
    public PriorityRetirementSplitDto? RetirementSplit { get; set; }

    /// <summary>The balance at the horizon under each scenario, lowest rate first.</summary>
    public List<PriorityScenarioBalanceDto> Scenarios { get; set; } = [];

    public int? HorizonYears { get; set; }
    public decimal? TotalContributed { get; set; }
}
