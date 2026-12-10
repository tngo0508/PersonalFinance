namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportNetWorthDto
{
    public decimal StartingBalance { get; set; }

    public decimal AnnualIncome { get; set; }

    public decimal AnnualSpending { get; set; }

    public decimal AnnualSavings { get; set; }

    public decimal AggressiveSavings { get; set; }

    public int CurrentAge { get; set; }

    public int RetirementAge { get; set; }

    public decimal BaseRoi { get; set; }

    public decimal ConservativeRoi { get; set; }

    public decimal AggressiveRoi { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
