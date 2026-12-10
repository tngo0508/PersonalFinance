namespace PersonalFinance.Shared.DTOs.InvestmentScenarios;

/// <summary>
/// Duplicates an Investment Scenario under a new name (the page writes "Copy of …" in the reader's language).
/// </summary>
public class DuplicateInvestmentScenarioRequestDto
{
    public string Name { get; set; } = string.Empty;
}
