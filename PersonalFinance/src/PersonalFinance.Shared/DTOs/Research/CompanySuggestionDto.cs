namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One suggestion for the Research company lookup's search box, from SEC's company ticker list.
/// </summary>
public sealed class CompanySuggestionDto
{
    /// <summary>The ticker as SEC lists it, e.g. <c>MSFT</c> or <c>BRK-B</c>.</summary>
    public string Ticker { get; set; } = string.Empty;

    /// <summary>The company's name as SEC lists it.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The exchange the ticker trades on, e.g. <c>Nasdaq</c>, or null when SEC lists none.</summary>
    public string? Exchange { get; set; }

    /// <summary>True when the ticker is a fund share class, which the Funds page covers instead.</summary>
    public bool IsFund { get; set; }
}
