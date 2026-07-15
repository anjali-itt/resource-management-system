using PRM.Contracts.Common;

namespace PRM.Contracts.Timesheets;

public interface ITimesheetService
{
    Task<Result<int>> SubmitAsync(int userId, SubmitTimesheetRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TimesheetSummary>>> ListMineAsync(int userId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TeamTimesheetSummary>>> ListForManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
}
