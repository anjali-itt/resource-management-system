using PRM.Contracts.Common;

namespace PRM.Contracts.Projects;

public interface IProjectManagementService
{
    Task<Result<int>> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ProjectListItem>>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ProjectListItem>>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
    Task<Result<ProjectDetail>> GetByIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default);
}
