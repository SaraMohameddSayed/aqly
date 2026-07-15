using Aqly.Domain.Common;

namespace Aqly.Domain.Entities;

public class Tag : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;

    private readonly List<IdeaTag> _ideaTags = new();
    public IReadOnlyCollection<IdeaTag> IdeaTags => _ideaTags.AsReadOnly();
}
