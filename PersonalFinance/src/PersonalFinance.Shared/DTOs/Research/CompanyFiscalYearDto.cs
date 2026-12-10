namespace PersonalFinance.Shared.DTOs.Research;

/// <summary>
/// One fiscal year of a Company Profile: the figures from the company's latest annual report for that year, and the
/// figures derived from them. Money is in US dollars, EPS in US dollars per share, shares in shares, and the derived
/// ratios are fractions (0.25 is 25%). A null is a figure that was not reported or cannot be derived.
/// </summary>
public sealed class CompanyFiscalYearDto
{
    /// <summary>The fiscal year as the company labels it, e.g. <c>2025</c>.</summary>
    public int FiscalYear { get; set; }

    /// <summary>The last day of the fiscal year, or null when only cover-page figures are known.</summary>
    public DateOnly? PeriodEnd { get; set; }

    /// <summary>Revenue.</summary>
    public decimal? Revenue { get; set; }

    /// <summary>Gross profit.</summary>
    public decimal? GrossProfit { get; set; }

    /// <summary>Net income (loss) attributable to the company.</summary>
    public decimal? NetIncome { get; set; }

    /// <summary>Diluted earnings per share.</summary>
    public decimal? DilutedEps { get; set; }

    /// <summary>Net cash provided by (used in) operating activities.</summary>
    public decimal? OperatingCashFlow { get; set; }

    /// <summary>Total assets at the fiscal year end.</summary>
    public decimal? TotalAssets { get; set; }

    /// <summary>Total liabilities at the fiscal year end.</summary>
    public decimal? TotalLiabilities { get; set; }

    /// <summary>Shareholders' equity at the fiscal year end.</summary>
    public decimal? Equity { get; set; }

    /// <summary>Common shares outstanding, as on the cover of the annual report.</summary>
    public decimal? SharesOutstanding { get; set; }

    /// <summary>Public Float (GLOSSARY.md), as on the cover of the annual report.</summary>
    public decimal? PublicFloat { get; set; }

    /// <summary>Gross profit / revenue.</summary>
    public decimal? GrossMargin { get; set; }

    /// <summary>Net income / revenue.</summary>
    public decimal? NetMargin { get; set; }

    /// <summary>Revenue / prior year's revenue − 1.</summary>
    public decimal? RevenueGrowth { get; set; }

    /// <summary>Diluted EPS / prior year's diluted EPS − 1.</summary>
    public decimal? EpsGrowth { get; set; }

    /// <summary>Total liabilities / shareholders' equity.</summary>
    public decimal? LiabilitiesToEquity { get; set; }
}
