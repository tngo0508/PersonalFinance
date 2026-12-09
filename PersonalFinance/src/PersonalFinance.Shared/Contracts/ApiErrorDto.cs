namespace PersonalFinance.Shared.Contracts;

/// <summary>
/// The body of every 4xx rejection the ApiService returns (ADR 0017, localized API errors spec §2.1). The Web app
/// renders each entry from its <see cref="ApiErrorEntryDto.Key"/> in the reader's language.
/// </summary>
public class ApiErrorDto
{
    /// <summary>The reasons the request was rejected, in the order they were found.</summary>
    public List<ApiErrorEntryDto> Errors { get; set; } = [];
}
