using PRM.Application.Projects.Health;

namespace PRM.Application.BackgroundJobs;

public sealed class ProjectHealthJob : IBackgroundJob
{
    private readonly IProjectHealthService _projectHealth;

    public ProjectHealthJob(IProjectHealthService projectHealth) => _projectHealth = projectHealth;

    public string Name => nameof(ProjectHealthJob);

    public Task RunAsync(CancellationToken cancellationToken = default)
        => _projectHealth.RecomputeAllAsync(cancellationToken);
}
