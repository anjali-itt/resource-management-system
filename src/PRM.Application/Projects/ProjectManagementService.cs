using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.Projects;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Projects;

public sealed class ProjectManagementService : IProjectManagementService
{
    private readonly IProjectRepository _projects;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectManagementService(
        IProjectRepository projects,
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateCommon(request.Name, request.StartDate, request.EndDate, request.TotalStoryPoints);
        if (!validation.IsSuccess) return Result<int>.Failure(validation.Error);

        var managerCheck = await EnsureManagerAsync(request.ManagerUserId, cancellationToken);
        if (!managerCheck.IsSuccess) return Result<int>.Failure(managerCheck.Error);

        var now = DateTime.UtcNow;
        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = (request.Description ?? string.Empty).Trim(),
            StartDate = request.StartDate.Date,
            EndDate = request.EndDate.Date,
            Status = request.Status,
            ManagerUserId = request.ManagerUserId,
            TotalStoryPoints = request.TotalStoryPoints,
            Health = ProjectHealth.ON_TRACK,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _projects.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(project.Id);
    }

    public async Task<Result<IReadOnlyList<ProjectListItem>>> ListAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _projects.ListAllAsync(cancellationToken);
        var items = projects.Select(ToListItem).ToList();
        return Result<IReadOnlyList<ProjectListItem>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<ProjectListItem>>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        var projects = await _projects.ListByManagerAsync(managerUserId, cancellationToken);
        var items = projects.Select(ToListItem).ToList();
        return Result<IReadOnlyList<ProjectListItem>>.Success(items);
    }

    public async Task<Result<ProjectDetail>> GetByIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null) return Result<ProjectDetail>.Failure($"Project {projectId} not found.");
        return Result<ProjectDetail>.Success(ToDetail(project));
    }

    public async Task<Result> UpdateAsync(int projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var validation = ValidateCommon(request.Name, request.StartDate, request.EndDate, request.TotalStoryPoints);
        if (!validation.IsSuccess) return validation;

        var project = await _projects.GetByIdAsync(projectId, cancellationToken);
        if (project is null) return Result.Failure($"Project {projectId} not found.");

        if (request.ManagerUserId != project.ManagerUserId)
        {
            var managerCheck = await EnsureManagerAsync(request.ManagerUserId, cancellationToken);
            if (!managerCheck.IsSuccess) return managerCheck;
        }

        project.Name = request.Name.Trim();
        project.Description = (request.Description ?? string.Empty).Trim();
        project.StartDate = request.StartDate.Date;
        project.EndDate = request.EndDate.Date;
        project.Status = request.Status;
        project.ManagerUserId = request.ManagerUserId;
        project.TotalStoryPoints = request.TotalStoryPoints;
        project.UpdatedAt = DateTime.UtcNow;

        _projects.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static Result ValidateCommon(string name, DateTime startDate, DateTime endDate, int totalStoryPoints)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure("Project name is required.");
        if (startDate.Date >= endDate.Date)
            return Result.Failure("Start date must be before end date.");
        if (totalStoryPoints < 0)
            return Result.Failure("Total story points cannot be negative.");
        return Result.Success();
    }

    private async Task<Result> EnsureManagerAsync(int managerUserId, CancellationToken cancellationToken)
    {
        var manager = await _users.GetByIdAsync(managerUserId, cancellationToken);
        if (manager is null) return Result.Failure($"Manager (user ID {managerUserId}) not found.");
        if (manager.Role != UserRole.Manager) return Result.Failure($"User {manager.Username} is not a Manager.");
        if (!manager.IsActive) return Result.Failure($"Manager {manager.Username} is inactive.");
        return Result.Success();
    }

    private static ProjectListItem ToListItem(Project project) => new(
        project.Id,
        project.Name,
        project.Manager?.FullName ?? "(unassigned)",
        project.EndDate,
        project.Status,
        project.Health,
        SumDoneStoryPoints(project),
        project.TotalStoryPoints);

    private static ProjectDetail ToDetail(Project project) => new(
        project.Id,
        project.Name,
        project.Description,
        project.StartDate,
        project.EndDate,
        project.Status,
        project.Health,
        project.ManagerUserId,
        project.Manager?.FullName ?? "(unassigned)",
        project.TotalStoryPoints,
        SumDoneStoryPoints(project));

    private static int SumDoneStoryPoints(Project project) =>
        project.Milestones.Where(m => m.Status == MilestoneStatus.DONE).Sum(m => m.StoryPoints);
}
