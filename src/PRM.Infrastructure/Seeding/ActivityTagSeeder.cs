using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Seeding;

public sealed class ActivityTagSeeder
{
    private static readonly string[] DefaultTagNames =
    {
        "Development",
        "Meetings",
        "Code Review",
        "Documentation",
        "Support",
    };

    private readonly AppDbContext _dbContext;

    public ActivityTagSeeder(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.ActivityTags
            .Select(t => t.Name)
            .ToListAsync(cancellationToken);

        var missing = DefaultTagNames
            .Where(name => !existing.Contains(name, StringComparer.OrdinalIgnoreCase))
            .Select(name => new ActivityTag { Name = name })
            .ToList();

        if (missing.Count == 0)
            return 0;

        await _dbContext.ActivityTags.AddRangeAsync(missing, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return missing.Count;
    }
}
