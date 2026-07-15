using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PRM.ConsoleApp;
using PRM.ConsoleApp.Composition;
using PRM.ConsoleApp.Ui;

const string ServerSectionName = "Server";
const string BaseUrlKey = "BaseUrl";

try
{
    using var host = Host.CreateDefaultBuilder(args)
        .ConfigureAppConfiguration(builder => builder
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false))
        .ConfigureServices((context, services) =>
        {
            var baseUrl = context.Configuration[$"{ServerSectionName}:{BaseUrlKey}"]
                ?? throw new InvalidOperationException(
                    $"'{ServerSectionName}:{BaseUrlKey}' is missing in appsettings.json.");

            services.AddPrmConsole(baseUrl);
        })
        .Build();

    var app = host.Services.GetRequiredService<PrmConsoleApplication>();
    await app.RunAsync();
}
catch (Exception ex)
{
    ConsoleWriter.Error($"Fatal error: {ex.Message}");
    ConsoleWriter.WriteLine(ex.ToString());
    Environment.ExitCode = 1;
}
