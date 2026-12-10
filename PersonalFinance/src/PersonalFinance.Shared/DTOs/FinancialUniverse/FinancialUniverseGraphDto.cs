using System.Text.Json.Serialization;
using PersonalFinance.Shared.DTOs.Currency;
using PersonalFinance.Shared.Enums;

namespace PersonalFinance.Shared.DTOs.FinancialUniverse;

/// <summary>
/// The Financial Universe for one month (spec #617): the nodes and edges derived from the Account's budget months,
/// Savings Goals, Net Worth parameters and Investment Scenarios. Every amount is in <see cref="CurrencyCode"/>, the
/// Reporting Currency (ADR 0016); a node keeps its native amount beside it. Nothing here is authored.
/// </summary>
public sealed class FinancialUniverseGraphDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    /// <summary>The ISO 4217 code every <see cref="FinancialUniverseNodeDto.Amount"/> is in: the Reporting Currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>The rates that converted amounts in other currencies, for the page's caption; null when none was needed.</summary>
    public ConversionDto? Conversion { get; set; }

    /// <summary>The budget source the income and expense nodes came from.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public BudgetDataSource BudgetSource { get; set; }

    /// <summary>Nodes in rank order, then display order within a rank.</summary>
    public List<FinancialUniverseNodeDto> Nodes { get; set; } = [];

    /// <summary>Edges in the order of their source nodes, then their target nodes.</summary>
    public List<FinancialUniverseEdgeDto> Edges { get; set; } = [];

    /// <summary>
    /// The months the page can switch to, newest first: every month the budget source has data for, the current
    /// month and this graph's own month, each once (spec #617, slice 3).
    /// </summary>
    public List<FinancialUniverseMonthDto> AvailableMonths { get; set; } = [];
}
