namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>A cited source.</summary>
public sealed class ContentSourceDto
{
    /// <summary>The page's name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The page.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>When the page was read.</summary>
    public DateOnly Accessed { get; set; }

    /// <summary>The tax year an IRS page describes.</summary>
    public int? TaxYear { get; set; }
}
