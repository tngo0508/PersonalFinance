namespace PersonalFinance.ApiService.Infrastructure;

/// <summary>Shortcuts on <see cref="ICurrencyConverter"/> that more than one class needs.</summary>
internal static class CurrencyConverterExtensions
{
    /// <summary>
    /// A conversion into the Account's Reporting Currency, prepared for <paramref name="amounts"/>: looks up the
    /// Account's Reporting Currency, then loads the rates those amounts need.
    /// </summary>
    public static async Task<ReportingConversion> PrepareForAccountAsync(this ICurrencyConverter converter,
        string userId, IEnumerable<MoneyAt> amounts, CancellationToken cancellationToken)
    {
        string reportingCurrency = await converter.GetReportingCurrencyAsync(userId, cancellationToken);
        return await converter.PrepareAsync(reportingCurrency, amounts, cancellationToken);
    }
}
