using Microsoft.Extensions.DependencyInjection;
using PRM.Infrastructure.Seeding;

namespace PRM.Server.Bootstrap;

internal static class SeedCommand
{
    public const string Name = "seed";

    public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        Console.WriteLine("Ensuring database schema...");
        await DatabaseInitializer.EnsureSchemaAsync(services, cancellationToken);

        using var scope = services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DefaultAdminSeeder>();

        Console.WriteLine("Seeding default admin...");
        var inserted = await seeder.SeedAsync(cancellationToken);

        if (inserted)
        {
            Console.WriteLine("Default admin seeded.");
            Console.WriteLine($"  Username : {seeder.SeededUsername}");
            Console.WriteLine($"  Password : {seeder.SeededTemporaryPassword}");
            Console.WriteLine("You will be required to change this password on first login.");
        }
        else
        {
            Console.WriteLine("An admin account already exists. No changes were made.");
        }
    }
}
