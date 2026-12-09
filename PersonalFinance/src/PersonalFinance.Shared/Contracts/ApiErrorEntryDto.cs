using System.Text.Json.Serialization;

namespace PersonalFinance.Shared.Contracts;

/// <summary>One reason a request was rejected.</summary>
public class ApiErrorEntryDto
{
    /// <summary>
    /// Localization key of the message (<c>MoneyPriorities.Validation.Purpose</c>), one of the
    /// <see cref="PersonalFinance.Shared.Constants.ApiErrorKeys"/> constants.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The English message, used when the Web app has no translation for <see cref="Key"/>.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>The request field the error is about, or <c>null</c> when it is about the whole request.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; set; }

    /// <summary>The named arguments of <see cref="Key"/>, or <c>null</c> when the message has none.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, ApiErrorArgDto>? Args { get; set; }
}
