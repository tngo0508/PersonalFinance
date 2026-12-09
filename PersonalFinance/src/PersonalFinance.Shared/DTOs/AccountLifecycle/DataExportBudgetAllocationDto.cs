namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportBudgetAllocationDto
{
    public string Period { get; set; } = string.Empty;

    public decimal MonthlyIncome { get; set; }

    public decimal HousingAmount { get; set; }

    public decimal FoodAmount { get; set; }

    public decimal TransportationAmount { get; set; }

    public decimal UtilitiesAmount { get; set; }

    public decimal InsuranceAmount { get; set; }

    public decimal HealthcareAmount { get; set; }

    public decimal SavingsAmount { get; set; }

    public decimal DebtRepaymentAmount { get; set; }

    public decimal EntertainmentAmount { get; set; }

    public decimal MiscellaneousAmount { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
