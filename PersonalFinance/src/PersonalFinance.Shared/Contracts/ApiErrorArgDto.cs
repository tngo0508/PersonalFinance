using System.Text.Json.Serialization;

namespace PersonalFinance.Shared.Contracts;

/// <summary>A named argument of an error message, typed so the Web app can format it for the reader's culture.</summary>
public class ApiErrorArgDto
{
    /// <summary>How <see cref="Value"/> is formatted.</summary>
    public ApiErrorArgKind Kind { get; set; }

    /// <summary>The value, culture-invariant (<c>10000000</c>, not <c>10,000,000</c>).</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>The ISO 4217 currency code of a <see cref="ApiErrorArgKind.Money"/> value, otherwise <c>null</c>.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; set; }
}
