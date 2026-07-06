namespace PRM.Application.BackgroundJobs;

public interface IBackgroundJob
{
    string Name { get; }
    Task RunAsync(CancellationToken cancellationToken = default);
}
