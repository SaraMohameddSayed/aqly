using Aqly.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aqly.Application.Common.Interfaces;

// Application depends only on this abstraction — never on EF Core's DbContext directly,
// keeping the layer persistence-ignorant and unit-testable.
public interface IApplicationDbContext
{
    DbSet<Idea> Ideas { get; }
    DbSet<Category> Categories { get; }
    DbSet<Tag> Tags { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
