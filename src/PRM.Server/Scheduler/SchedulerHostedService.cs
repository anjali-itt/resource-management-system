using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PRM.Application.BackgroundJobs;

namespace PRM.Server.Scheduler;

internal sealed class SchedulerHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly SchedulerSettings _settings;
    private readonly ILogger<SchedulerHostedService> _logger;

    public SchedulerHostedService(
        IServiceProvider serviceProvider,
        IOptions<SchedulerSettings> settings,
        ILogger<SchedulerHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Scheduler started. Initial delay {InitialDelay}s, interval {Interval}s.",
            _settings.InitialDelaySeconds,
            _settings.IntervalSeconds);

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(_settings.InitialDelaySeconds), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await RunJobsAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(_settings.IntervalSeconds), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // graceful shutdown
        }
    }

    private async Task RunJobsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var jobs = scope.ServiceProvider.GetServices<IBackgroundJob>();

        foreach (var job in jobs)
        {
            if (cancellationToken.IsCancellationRequested) return;

            try
            {
                await job.RunAsync(cancellationToken);
                _logger.LogInformation("Job '{Job}' completed.", job.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Job '{Job}' failed.", job.Name);
            }
        }
    }
}
