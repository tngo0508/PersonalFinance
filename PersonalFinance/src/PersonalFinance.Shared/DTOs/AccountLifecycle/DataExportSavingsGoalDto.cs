namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportSavingsGoalDto
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal TargetAmount { get; set; }

    public decimal CurrentAmount { get; set; }

    public DateTime? TargetDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    /// <summary>The goal's deposits and withdrawals, oldest first.</summary>
    public List<DataExportContributionDto> Contributions { get; set; } = [];
}
