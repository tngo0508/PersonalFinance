namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One month of the macro dataset; a series with no value for the month is null.
/// </summary>
public sealed class MacroMonthDto
{
    /// <summary>The first day of the month.</summary>
    public DateOnly Month { get; set; }

    /// <summary>CPI-U, all items, US city average, not seasonally adjusted (1982-84 = 100).</summary>
    public decimal? ConsumerPrices { get; set; }

    /// <summary>The effective federal funds rate, monthly average, in percent a year.</summary>
    public decimal? FedFunds { get; set; }

    /// <summary>The 3-month Treasury bill rate, monthly average, in percent a year.</summary>
    public decimal? TreasuryBill { get; set; }
}
