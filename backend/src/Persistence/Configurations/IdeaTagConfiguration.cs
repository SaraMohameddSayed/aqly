using Aqly.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aqly.Persistence.Configurations;

public class IdeaTagConfiguration : IEntityTypeConfiguration<IdeaTag>
{
    public void Configure(EntityTypeBuilder<IdeaTag> builder)
    {
        builder.HasKey(it => new { it.IdeaId, it.TagId });

        builder.HasOne(it => it.Idea).WithMany(i => i.IdeaTags).HasForeignKey(it => it.IdeaId);
        builder.HasOne(it => it.Tag).WithMany(t => t.IdeaTags).HasForeignKey(it => it.TagId);
    }
}
