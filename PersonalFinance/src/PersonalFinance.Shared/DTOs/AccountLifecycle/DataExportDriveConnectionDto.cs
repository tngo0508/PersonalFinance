namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportDriveConnectionDto
{
    public string Name { get; set; } = string.Empty;

    public string FolderUrl { get; set; } = string.Empty;

    public string SyncStatus { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? LastSyncedAtUtc { get; set; }
}
