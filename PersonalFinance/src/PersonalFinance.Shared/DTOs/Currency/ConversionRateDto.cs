namespace PersonalFinance.Shared.DTOs.Currency;

/// <summary>One exchange rate a conversion used: units of <see cref="QuoteCurrency"/> per one <see cref="BaseCurrency"/>.</summary>
public sealed class ConversionRateDto
{
    /// <summary>The base of the stored rate, always <c>USD</c>.</summary>
    public string BaseCurrency { get; set; } = string.Empty;

    /// <summary>The quoted currency, e.g. <c>VND</c>.</summary>
    public string QuoteCurrency { get; set; } = string.Empty;

    /// <summary>Units of the quote currency per one unit of the base.</summary>
    public decimal Rate { get; set; }

    /// <summary>The day the rate is for: the most recent one used when amounts were dated.</summary>
    public DateOnly Date { get; set; }

    /// <summary>True when a rate stood in for a day more than three days after it (the nearest prior rate was used).</summary>
    public bool IsStale { get; set; }

    /// <summary>True when dated amounts (transactions, monthly lines) each used their own day's rate.</summary>
    public bool IsDated { get; set; }
}
