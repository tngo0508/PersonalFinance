using PersonalFinance.Shared.Contracts;

namespace PersonalFinance.Shared.DTOs.MoneyPriorities;

/// <summary>
/// An authored Priority Tree: its nodes and edges in authored order, with the English wording. Web draws the diagrams
/// and words the path from it, translating each label by its node id or edge (ADR 0017: the ApiService stays
/// language-free); the English is the fallback for a node Web has no key for.
/// </summary>
public class PriorityTreeDto
{
    /// <summary>The tree version stored on each Priority Walk.</summary>
    public int Version { get; set; }

    /// <summary>The start node, then the questions, then the leaves.</summary>
    public List<PriorityTreeNodeDto> Nodes { get; set; } = [];

    /// <summary>Every edge, in authored order: the diagrams style edges by their index in this list.</summary>
    public List<PriorityTreeEdgeDto> Edges { get; set; } = [];
}
