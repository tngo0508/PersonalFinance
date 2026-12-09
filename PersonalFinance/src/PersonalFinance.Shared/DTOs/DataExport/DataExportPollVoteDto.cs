namespace PersonalFinance.Shared.DTOs.DataExport;

public class DataExportPollVoteDto
{
    public string? Question { get; set; }

    public string? Answer { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
