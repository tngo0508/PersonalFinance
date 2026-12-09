using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// A Priority Walk as the result card shows it: the suggested priority, its figures recomputed from the stored answers,
/// the path's node ids with the tree they walk, and the stated assumptions. Every figure is full precision; the page
/// rounds once, at display.
/// </summary>
public class PriorityWalkResultDto
{
    /// <summary>The Priority Walk's id, for Earlier results and the Purpose Note.</summary>
    public int WalkId { get; set; }

    /// <summary>When the Walk was saved (UTC).</summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>The Priority Tree version the Walk was answered against.</summary>
    public int TreeVersion { get; set; }

    /// <summary>The leaf the path ends at, e.g. <c>L1</c>.</summary>
    public string LeafId { get; set; } = string.Empty;

    /// <summary>The leaf's label, e.g. "Pay down the high-interest debt first".</summary>
    public string LeafLabel { get; set; } = string.Empty;

    /// <summary>The ISO 4217 currency of the Walk's amounts and every figure worked out from them (ADR 0016).</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// The leaf's label as the end of the headline sentence, e.g. "Pay down the high-interest debt first.", for
    /// "Put your $500.00 a month toward: ...".
    /// </summary>
    public string HeadlineLeafLabel { get; set; } = string.Empty;

    /// <summary>The extra monthly amount the user entered, with its cents.</summary>
    public decimal MonthlyAmount { get; set; }

    /// <summary>The user's Purpose, if any.</summary>
    public string? Purpose { get; set; }

    /// <summary>The stored answers, off-path ones null.</summary>
    public PriorityWalkAnswersDto Answers { get; set; } = new();

    /// <summary>The leaf's dollar figures, recomputed from the stored answers.</summary>
    public PriorityLeafFiguresDto Figures { get; set; } = new();

    /// <summary>
    /// The path's node ids from the start node to the leaf, e.g. <c>S</c>, <c>Q1</c>, <c>L1</c>: a walk of
    /// <see cref="Tree"/>. Web words the "Your path" sentences and highlights the diagrams from them.
    /// </summary>
    public List<string> PathNodeIds { get; set; } = [];

    /// <summary>The Priority Tree the Walk was answered against (<see cref="TreeVersion"/>).</summary>
    public PriorityTreeDto Tree { get; set; } = new();

    /// <summary>The tax year of the IRS limits used, when the path reached the limit question; otherwise null.</summary>
    public int? LimitsTaxYear { get; set; }

    /// <summary>The fixed rates behind the figures.</summary>
    public PriorityAssumptionsDto Assumptions { get; set; } = new();

    /// <summary>The estimate disclaimer shown under every result.</summary>
    public string Disclaimer { get; set; } = string.Empty;

    /// <summary>The Purpose Note saved onto the Walk, or null when none has been written yet.</summary>
    public string? PurposeNote { get; set; }
}
