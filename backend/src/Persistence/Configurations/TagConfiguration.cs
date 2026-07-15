using Aqly.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aqly.Persistence.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.Property(t => t.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(t => new { t.UserId, t.Name }).IsUnique();

        builder.HasMany(t => t.IdeaTags).WithOne(it => it.Tag).HasForeignKey(it => it.TagId);
    }
}
