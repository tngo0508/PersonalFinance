namespace PersonalFinance.Shared.DTOs.DataExport;

public class DataExportAiUsageDto
{
    public string Endpoint { get; set; } = string.Empty;

    public int PromptTokens { get; set; }

    public int CompletionTokens { get; set; }

    public decimal EstimatedCostUsd { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
