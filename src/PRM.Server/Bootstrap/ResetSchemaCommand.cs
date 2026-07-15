using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PRM.Infrastructure.Persistence;
using PRM.Infrastructure.Seeding;

namespace PRM.Server.Bootstrap;

internal static class ResetSchemaCommand
{
    public const string Name = "reset-schema";

    public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        Console.WriteLine("WARNING: this will DROP the PRM database and re-create the schema.");
        Console.WriteLine("All existing data will be lost. The default admin will be re-seeded.");
        Console.Write("Type 'RESET' to continue (anything else cancels): ");
        var input = Console.ReadLine()?.Trim();
        if (!string.Equals(input, "RESET", StringComparison.Ordinal))
        {
            Console.WriteLine("Cancelled. No changes made.");
            return;
        }

        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Console.WriteLine("Dropping database...");
        await dbContext.Database.EnsureDeletedAsync(cancellationToken);

        Console.WriteLine("Re-creating schema...");
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        Console.WriteLine("Seeding system configuration...");
        var systemConfigSeeder = scope.ServiceProvider.GetRequiredService<SystemConfigSeeder>();
        await systemConfigSeeder.SeedAsync(cancellationToken);

        Console.WriteLine("Seeding activity tags...");
        var activityTagSeeder = scope.ServiceProvider.GetRequiredService<ActivityTagSeeder>();
        await activityTagSeeder.SeedAsync(cancellationToken);

        Console.WriteLine("Seeding default admin...");
        var seeder = scope.ServiceProvider.GetRequiredService<DefaultAdminSeeder>();
        var inserted = await seeder.SeedAsync(cancellationToken);

        Console.WriteLine("Database reset complete.");
        if (inserted)
        {
            Console.WriteLine($"  Username : {seeder.SeededUsername}");
            Console.WriteLine($"  Password : {seeder.SeededTemporaryPassword}");
        }
    }
}
