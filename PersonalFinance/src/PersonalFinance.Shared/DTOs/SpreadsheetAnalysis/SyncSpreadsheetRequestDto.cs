namespace PersonalFinance.Shared.DTOs.SpreadsheetAnalysis;

public class SyncSpreadsheetRequestDto
{
    public int ConnectionId { get; set; }
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public bool? Overwrite { get; set; }
}
