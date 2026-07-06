using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PRM.Infrastructure.Persistence;
using PRM.Infrastructure.Seeding;

namespace PRM.Server.Bootstrap;

internal static class DatabaseInitializer
{
    public static async Task EnsureSchemaAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        var systemConfigSeeder = scope.ServiceProvider.GetRequiredService<SystemConfigSeeder>();
        await systemConfigSeeder.SeedAsync(cancellationToken);

        var activityTagSeeder = scope.ServiceProvider.GetRequiredService<ActivityTagSeeder>();
        await activityTagSeeder.SeedAsync(cancellationToken);
    }
}
