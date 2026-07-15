using Aqly.Domain.Common;

namespace Aqly.Domain.Entities;

public class Category : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Icon { get; set; }

    private readonly List<Idea> _ideas = new();
    public IReadOnlyCollection<Idea> Ideas => _ideas.AsReadOnly();
}
