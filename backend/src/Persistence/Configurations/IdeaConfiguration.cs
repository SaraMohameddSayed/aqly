using Aqly.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aqly.Persistence.Configurations;

public class IdeaConfiguration : IEntityTypeConfiguration<Idea>
{
    public void Configure(EntityTypeBuilder<Idea> builder)
    {
        builder.Property(i => i.Title).HasMaxLength(200).IsRequired();
        builder.Property(i => i.Content).HasMaxLength(8000).IsRequired();

        builder.HasOne(i => i.Category)
            .WithMany(c => c.Ideas)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // Composite/covering indexes for the exact access patterns the API needs:
        // per-user recent feed, per-user search, per-user archived/favorite/pinned filters.
        builder.HasIndex(i => new { i.UserId, i.IsArchived, i.CreatedAt });
        builder.HasIndex(i => new { i.UserId, i.IsFavorite });
        builder.HasIndex(i => new { i.UserId, i.IsPinned });
        builder.HasIndex(i => i.Title);
    }
}
