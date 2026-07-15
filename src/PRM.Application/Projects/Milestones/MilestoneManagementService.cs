using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.Projects.Milestones;
using PRM.Domain.Entities;

namespace PRM.Application.Projects.Milestones;

public sealed class MilestoneManagementService : IMilestoneService
{
    private readonly IProjectRepository _projects;
    private readonly IMilestoneRepository _milestones;
    private readonly IUnitOfWork _unitOfWork;

    public MilestoneManagementService(
        IProjectRepository projects,
        IMilestoneRepository milestones,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _milestones = milestones;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<MilestoneItem>>> ListForProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null) return Result<IReadOnlyList<MilestoneItem>>.Failure($"Project {projectId} not found.");

        var milestones = await _milestones.ListForProjectAsync(projectId, cancellationToken);
        var items = milestones
            .Select(m => new MilestoneItem(m.Id, m.ProjectId, m.Title, m.DueDate, m.StoryPoints, m.Status))
            .ToList();
        return Result<IReadOnlyList<MilestoneItem>>.Success(items);
    }

    public async Task<Result> AddAsync(int projectId, AddMilestoneRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return Result.Failure("Milestone title is required.");
        if (request.StoryPoints < 0)
            return Result.Failure("Story points cannot be negative.");

        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null) return Result.Failure($"Project {projectId} not found.");

        var now = DateTime.UtcNow;
        var milestone = new Milestone
        {
            ProjectId = projectId,
            Title = request.Title.Trim(),
            DueDate = request.DueDate.Date,
            StoryPoints = request.StoryPoints,
            Status = Domain.Enums.MilestoneStatus.NOT_STARTED,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _milestones.AddAsync(milestone, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdateStatusAsync(int projectId, int milestoneId, UpdateMilestoneStatusRequest request, CancellationToken cancellationToken = default)
    {
        var milestone = await _milestones.FindAsync(projectId, milestoneId, cancellationToken);
        if (milestone is null) return Result.Failure("Milestone not found on this project.");

        milestone.Status = request.Status;
        milestone.UpdatedAt = DateTime.UtcNow;
        _milestones.Update(milestone);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
