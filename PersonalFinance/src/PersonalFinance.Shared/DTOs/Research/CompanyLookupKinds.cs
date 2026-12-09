namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// The kinds of answer a Company Profile lookup can give (<see cref="CompanyLookupResultDto.Kind"/>).
/// </summary>
public static class CompanyLookupKinds
{
    /// <summary>An SEC-registered company: <see cref="CompanyLookupResultDto.Profile"/> holds its Company Profile.</summary>
    public const string Profile = "profile";

    /// <summary>A mutual fund or ETF share class: funds are shown on the Funds page, not as a Company
    /// Profile.</summary>
    public const string Fund = "fund";

    /// <summary>A ticker SEC does not list.</summary>
    public const string NotFound = "notFound";
}
