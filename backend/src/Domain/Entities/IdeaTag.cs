namespace Aqly.Domain.Entities;

// Explicit join entity (not a shadow many-to-many) so it can carry future metadata
// (e.g. relevance score once AI tagging lands) without a breaking schema change.
public class IdeaTag
{
    public Guid IdeaId { get; set; }
    public Idea Idea { get; set; } = null!;

    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}
