using Aqly.Domain.Common;
using Aqly.Domain.Enums;

namespace Aqly.Domain.Entities;

public class Idea : BaseAuditableEntity
{
    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    public Mood Mood { get; set; } = Mood.Neutral;
    public ImportanceLevel Importance { get; set; } = ImportanceLevel.Medium;

    public bool IsFavorite { get; set; }
    public bool IsPinned { get; set; }
    public bool IsArchived { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }

    private readonly List<IdeaTag> _ideaTags = new();
    public IReadOnlyCollection<IdeaTag> IdeaTags => _ideaTags.AsReadOnly();

    // --- Future-ready extension points (kept null/empty until those features ship) ---
    // public string? EmbeddingVectorId { get; set; }      // semantic search / vector DB pointer
    // public string? SourceUrl { get; set; }               // captured link
    // public string? ImagePath { get; set; }               // screenshot / OCR source
    // public string? AiSummary { get; set; }               // AI summarization

    public void Archive()
    {
        IsArchived = true;
        ArchivedAt = DateTimeOffset.UtcNow;
    }

    public void Restore()
    {
        IsArchived = false;
        ArchivedAt = null;
    }

    public void ToggleFavorite() => IsFavorite = !IsFavorite;
    public void TogglePin() => IsPinned = !IsPinned;
}
