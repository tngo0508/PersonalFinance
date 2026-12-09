namespace PersonalFinance.Shared.DTOs.AccountLifecycle;

public class DataExportConsentDto
{
    public string PolicyVersion { get; set; } = string.Empty;

    public bool AcceptedTerms { get; set; }

    public bool AcceptedPrivacy { get; set; }

    public string? IpAddress { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
