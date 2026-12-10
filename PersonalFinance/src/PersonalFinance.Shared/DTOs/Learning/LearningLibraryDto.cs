namespace PersonalFinance.Shared.DTOs.Learning;

/// <summary>
/// The Library (GLOSSARY.md) in one Language: every Topic in shelf order, each with its Term Entries by Term. A Topic
/// with no entries yet is listed with none.
/// </summary>
public sealed class LearningLibraryDto
{
    /// <summary>The six Topics, in shelf order.</summary>
    public List<LearningTopicDto> Topics { get; set; } = [];
}
