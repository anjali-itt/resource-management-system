using PRM.Application.Abstractions.Persistence;
using PRM.Application.Email;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Projects.Health;

public sealed class ProjectHealthService : IProjectHealthService
{
    private readonly IProjectRepository _projects;
    private readonly ISystemConfigRepository _systemConfig;
    private readonly IAtRiskEmailNotifier _atRiskNotifier;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectHealthService(
        IProjectRepository projects,
        ISystemConfigRepository systemConfig,
        IAtRiskEmailNotifier atRiskNotifier,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _systemConfig = systemConfig;
        _atRiskNotifier = atRiskNotifier;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> RecomputeAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            return Result.Failure($"Project {projectId} not found.");

        var thresholds = await LoadThresholdsAsync(cancellationToken);
        if (thresholds is null)
            return Result.Failure("System configuration has not been initialised.");

        var transitioned = ApplyHealth(project, thresholds, DateTime.UtcNow);
        if (!transitioned) return Result.Success();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        if (project.Health == ProjectHealth.AT_RISK)
            await _atRiskNotifier.NotifyAsync(project, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<int>> RecomputeAllAsync(CancellationToken cancellationToken = default)
    {
        var thresholds = await LoadThresholdsAsync(cancellationToken);
        if (thresholds is null)
            return Result<int>.Failure("System configuration has not been initialised.");

        var projects = await _projects.ListAllAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var changed = 0;
        var freshlyAtRisk = new List<Project>();

        foreach (var project in projects)
        {
            if (!ApplyHealth(project, thresholds, now)) continue;
            changed++;
            if (project.Health == ProjectHealth.AT_RISK)
                freshlyAtRisk.Add(project);
        }

        if (changed > 0)
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var project in freshlyAtRisk)
            await _atRiskNotifier.NotifyAsync(project, cancellationToken);

        return Result<int>.Success(changed);
    }

    private bool ApplyHealth(Project project, ProjectHealthThresholds thresholds, DateTime now)
    {
        var newHealth = ProjectHealthCalculator.Calculate(project, thresholds, now);
        if (project.Health == newHealth) return false;

        project.Health = newHealth;
        project.UpdatedAt = now;
        _projects.Update(project);
        return true;
    }

    private async Task<ProjectHealthThresholds?> LoadThresholdsAsync(CancellationToken cancellationToken)
    {
        var config = await _systemConfig.GetAsync(cancellationToken);
        return config is null
            ? null
            : new ProjectHealthThresholds(
                config.ProjectHealthAmberThresholdPercent,
                config.ProjectHealthRedThresholdPercent);
    }
}
