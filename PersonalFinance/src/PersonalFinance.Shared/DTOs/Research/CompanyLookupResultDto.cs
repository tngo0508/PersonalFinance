namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The answer to a Company Profile lookup by ticker: a profile, a fund, or a ticker SEC does not list.
/// </summary>
public sealed class CompanyLookupResultDto
{
    /// <summary>One of <see cref="CompanyLookupKinds"/>.</summary>
    public string Kind { get; set; } = CompanyLookupKinds.NotFound;

    /// <summary>The ticker that was looked up, in upper case.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The Company Profile when <see cref="Kind"/> is <see cref="CompanyLookupKinds.Profile"/>.</summary>
    public CompanyProfileDto? Profile { get; set; }

    /// <summary>
    /// True when the profile's press releases can be read; false for a fund, an unlisted ticker, or when ApiService
    /// has press releases switched off, in which case the page leaves the section out.
    /// </summary>
    public bool PressReleasesAvailable { get; set; }
}
