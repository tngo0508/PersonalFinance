namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>Today's Review (GLOSSARY.md): up to three flash cards from earlier Lessons.</summary>
public sealed class ReviewDto
{
    /// <summary>The cards to show, in order; empty on Day 1 and after the Journey ends.</summary>
    public List<ReviewCardDto> Cards { get; set; } = [];
}
