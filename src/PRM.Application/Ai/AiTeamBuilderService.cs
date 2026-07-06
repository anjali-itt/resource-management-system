using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Ai;
using PRM.Contracts.Common;
using PRM.Domain.Entities;
using PRM.Domain.Enums;

namespace PRM.Application.Ai;

public sealed class AiTeamBuilderService : IAiTeamBuilderService
{
    private const int MinQuantity = 1;
    private const int MaxQuantity = 10;

    private readonly IEmployeeRepository _employees;
    private readonly IEmployeeSkillRepository _employeeSkills;
    private readonly IAllocationRepository _allocations;

    public AiTeamBuilderService(
        IEmployeeRepository employees,
        IEmployeeSkillRepository employeeSkills,
        IAllocationRepository allocations)
    {
        _employees = employees;
        _employeeSkills = employeeSkills;
        _allocations = allocations;
    }

    public async Task<Result<TeamBuilderResponse>> BuildAsync(TeamBuilderRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Roles is null || request.Roles.Count == 0)
            return Result<TeamBuilderResponse>.Failure("Provide at least one role.");

        foreach (var role in request.Roles)
        {
            if (string.IsNullOrWhiteSpace(role.Title))
                return Result<TeamBuilderResponse>.Failure("Every role must have a title.");
            if (role.RequiredSkills is null || role.RequiredSkills.Count == 0)
                return Result<TeamBuilderResponse>.Failure($"Role '{role.Title}' must list at least one required skill.");
            if (role.Quantity is < MinQuantity or > MaxQuantity)
                return Result<TeamBuilderResponse>.Failure($"Role '{role.Title}' quantity must be between {MinQuantity} and {MaxQuantity}.");
        }

        var availableFromDate = (request.AvailableFromDate ?? DateTime.UtcNow.Date).Date;

        var activeEmployees = (await _employees.ListAllAsync(cancellationToken))
            .Where(e => e.IsActive)
            .ToList();

        var allSkills = await _employeeSkills.ListAllAsync(cancellationToken);
        var skillsByEmployee = allSkills.ToLookup(s => s.EmployeeId);

        var employeeIds = activeEmployees.Select(e => e.Id).ToList();
        var allocations = await _allocations.ListActiveForEmployeesAsync(employeeIds, cancellationToken);
        var allocationsByEmployee = allocations.ToLookup(a => a.EmployeeId);

        var candidatePools = request.Roles
            .Select(role => new
            {
                Role = role,
                Candidates = FindCandidates(role, activeEmployees, skillsByEmployee),
            })
            .ToList();

        var orderedRoles = candidatePools
            .OrderBy(r => r.Candidates.Count)
            .ThenBy(r => r.Role.Title)
            .ToList();

        var assigned = new HashSet<int>();
        var filled = new List<RoleAssignment>();
        var unfilled = new List<RoleGap>();

        foreach (var pool in orderedRoles)
        {
            var remaining = pool.Role.Quantity;
            var poolMinusAssigned = pool.Candidates.Where(c => !assigned.Contains(c.Employee.Id)).ToList();

            while (remaining > 0)
            {
                var pick = PickBestAvailable(poolMinusAssigned, allocationsByEmployee, availableFromDate);
                if (pick is null)
                {
                    unfilled.Add(BuildGap(pool.Role, pool.Candidates, poolMinusAssigned, allocationsByEmployee, availableFromDate));
                    break;
                }

                filled.Add(BuildAssignment(pool.Role, pick.Employee, pick.MatchedSkills, allocationsByEmployee, availableFromDate));
                assigned.Add(pick.Employee.Id);
                poolMinusAssigned.Remove(pick);
                remaining--;
            }
        }

        var response = new TeamBuilderResponse(
            availableFromDate,
            filled,
            unfilled,
            DateTime.UtcNow);

        return Result<TeamBuilderResponse>.Success(response);
    }

    private static List<CandidateMatch> FindCandidates(
        TeamBuilderRoleInput role,
        IReadOnlyList<Employee> employees,
        ILookup<int, EmployeeSkill> skillsByEmployee)
    {
        var results = new List<CandidateMatch>();
        foreach (var employee in employees)
        {
            var employeeSkills = skillsByEmployee[employee.Id].ToList();
            var matched = new List<string>();
            var meetsAll = true;

            foreach (var required in role.RequiredSkills)
            {
                var match = employeeSkills.FirstOrDefault(es =>
                    string.Equals(es.Skill?.Name, required.SkillName, StringComparison.OrdinalIgnoreCase)
                    && (int)es.Proficiency >= (int)required.MinProficiency);

                if (match is null)
                {
                    meetsAll = false;
                    break;
                }
                matched.Add(match.Skill!.Name);
            }

            if (meetsAll)
                results.Add(new CandidateMatch(employee, matched));
        }
        return results;
    }

    private static CandidateMatch? PickBestAvailable(
        IReadOnlyList<CandidateMatch> candidates,
        ILookup<int, Allocation> allocationsByEmployee,
        DateTime asOfDate)
    {
        var available = candidates
            .Select(c => new
            {
                Candidate = c,
                Utilisation = CurrentUtilisation(allocationsByEmployee[c.Employee.Id], asOfDate),
            })
            .Where(x => x.Utilisation == 0)
            .OrderBy(x => x.Candidate.Employee.Id)
            .ToList();

        return available.FirstOrDefault()?.Candidate;
    }

    private static RoleAssignment BuildAssignment(
        TeamBuilderRoleInput role,
        Employee employee,
        IReadOnlyList<string> matchedSkills,
        ILookup<int, Allocation> allocationsByEmployee,
        DateTime asOfDate)
    {
        var utilisation = CurrentUtilisation(allocationsByEmployee[employee.Id], asOfDate);
        var reason = $"Matches all required skills [{string.Join(", ", matchedSkills)}]; currently on bench.";

        return new RoleAssignment(
            role.Title,
            employee.Id,
            employee.User?.FullName ?? $"Employee #{employee.Id}",
            employee.Department,
            utilisation,
            matchedSkills,
            reason);
    }

    private static RoleGap BuildGap(
        TeamBuilderRoleInput role,
        IReadOnlyList<CandidateMatch> fullPool,
        IReadOnlyList<CandidateMatch> unassignedPool,
        ILookup<int, Allocation> allocationsByEmployee,
        DateTime asOfDate)
    {
        if (fullPool.Count == 0)
        {
            var requiredList = string.Join(", ", role.RequiredSkills.Select(s => $"{s.SkillName} ({s.MinProficiency})"));
            return new RoleGap(
                role.Title,
                GapReason.NO_SKILL_MATCH,
                $"No active employee has all required skills: {requiredList}. Consider hiring or upskilling.",
                SoonestAvailableEmployeeId: null,
                SoonestAvailableEmployeeName: null,
                SoonestAvailableFromDate: null);
        }

        var soonest = unassignedPool
            .Select(c => new
            {
                Candidate = c,
                FreeFrom = EarliestFreeDate(allocationsByEmployee[c.Employee.Id], asOfDate),
            })
            .OrderBy(x => x.FreeFrom)
            .FirstOrDefault();

        if (soonest is null)
        {
            return new RoleGap(
                role.Title,
                GapReason.ALL_QUALIFIED_BUSY,
                "All qualified employees are already assigned to other roles in this team plan.",
                SoonestAvailableEmployeeId: null,
                SoonestAvailableEmployeeName: null,
                SoonestAvailableFromDate: null);
        }

        return new RoleGap(
            role.Title,
            GapReason.ALL_QUALIFIED_BUSY,
            $"{soonest.Candidate.Employee.User?.FullName ?? $"Employee #{soonest.Candidate.Employee.Id}"} qualifies but is allocated until {soonest.FreeFrom:yyyy-MM-dd}. Plan around their availability.",
            soonest.Candidate.Employee.Id,
            soonest.Candidate.Employee.User?.FullName,
            soonest.FreeFrom);
    }

    private static int CurrentUtilisation(IEnumerable<Allocation> allocations, DateTime asOfDate) =>
        allocations
            .Where(a => a.FromDate.Date <= asOfDate && a.ToDate.Date >= asOfDate)
            .Sum(a => a.UtilisationPercent);

    private static DateTime EarliestFreeDate(IEnumerable<Allocation> allocations, DateTime asOfDate)
    {
        var active = allocations
            .Where(a => a.FromDate.Date <= asOfDate && a.ToDate.Date >= asOfDate)
            .ToList();

        return active.Count == 0 ? asOfDate : active.Max(a => a.ToDate.Date).AddDays(1);
    }

    private sealed record CandidateMatch(Employee Employee, IReadOnlyList<string> MatchedSkills);
}
