using PRM.Application.Abstractions.Persistence;
using PRM.Contracts.Common;
using PRM.Contracts.Employees.Skills;
using PRM.Domain.Entities;

namespace PRM.Application.Employees.Skills;

public sealed class EmployeeSkillManagementService : IEmployeeSkillService
{
    private readonly IEmployeeRepository _employees;
    private readonly ISkillRepository _skills;
    private readonly IEmployeeSkillRepository _employeeSkills;
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeSkillManagementService(
        IEmployeeRepository employees,
        ISkillRepository skills,
        IEmployeeSkillRepository employeeSkills,
        IUnitOfWork unitOfWork)
    {
        _employees = employees;
        _skills = skills;
        _employeeSkills = employeeSkills;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<EmployeeSkillItem>>> ListForEmployeeAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result<IReadOnlyList<EmployeeSkillItem>>.Failure($"Employee {employeeId} not found.");

        var rows = await _employeeSkills.ListForEmployeeAsync(employeeId, cancellationToken);
        var items = rows
            .Select(es => new EmployeeSkillItem(
                es.SkillId,
                es.Skill?.Name ?? string.Empty,
                es.Skill?.Category ?? default,
                es.Proficiency))
            .ToList();

        return Result<IReadOnlyList<EmployeeSkillItem>>.Success(items);
    }

    public async Task<Result> AddAsync(
        int employeeId,
        AddSkillRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.SkillName))
            return Result.Failure("Skill name is required.");

        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee is null)
            return Result.Failure($"Employee {employeeId} not found.");

        var skillName = request.SkillName.Trim();
        var skill = await _skills.FindByNameAsync(skillName, cancellationToken);
        if (skill is null)
        {
            skill = new Skill { Name = skillName, Category = request.Category };
            await _skills.AddAsync(skill, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var existing = await _employeeSkills.FindAsync(employeeId, skill.Id, cancellationToken);
        if (existing is not null)
            return Result.Failure(
                $"'{skill.Name}' is already on this employee. Use Update Proficiency to change the level.");

        var employeeSkill = new EmployeeSkill
        {
            EmployeeId = employeeId,
            SkillId = skill.Id,
            Proficiency = request.Proficiency,
        };
        await _employeeSkills.AddAsync(employeeSkill, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdateProficiencyAsync(
        int employeeId,
        int skillId,
        UpdateProficiencyRequest request,
        CancellationToken cancellationToken = default)
    {
        var employeeSkill = await _employeeSkills.FindAsync(employeeId, skillId, cancellationToken);
        if (employeeSkill is null)
            return Result.Failure("That skill is not on this employee.");

        employeeSkill.Proficiency = request.Proficiency;
        _employeeSkills.Update(employeeSkill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RemoveAsync(
        int employeeId,
        int skillId,
        CancellationToken cancellationToken = default)
    {
        var employeeSkill = await _employeeSkills.FindAsync(employeeId, skillId, cancellationToken);
        if (employeeSkill is null)
            return Result.Failure("That skill is not on this employee.");

        _employeeSkills.Remove(employeeSkill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
