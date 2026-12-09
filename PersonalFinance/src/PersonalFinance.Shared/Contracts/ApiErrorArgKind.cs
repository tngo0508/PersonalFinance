using System.Text.Json.Serialization;

namespace PersonalFinance.Shared.Contracts;

/// <summary>How an <see cref="ApiErrorArgDto"/> value is formatted. Serialized as its name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ApiErrorArgKind
{
    /// <summary>Shown as is.</summary>
    Text,

    /// <summary>An invariant number, formatted for the reader's culture.</summary>
    Number,

    /// <summary>An invariant amount, formatted as currency in <see cref="ApiErrorArgDto.Currency"/>.</summary>
    Money
}
