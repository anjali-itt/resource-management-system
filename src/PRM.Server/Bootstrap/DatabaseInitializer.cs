using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PRM.Infrastructure.Persistence;

namespace PRM.Server.Bootstrap;

internal static class DatabaseInitializer
{
    public static async Task EnsureSchemaAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }
}
