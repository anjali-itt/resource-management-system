using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Ai;
using PRM.Application.Tests.TestData;
using PRM.Contracts.Ai;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Ai;

public class AiTeamBuilderServiceTests
{
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IEmployeeSkillRepository> _employeeSkills = new();
    private readonly Mock<IAllocationRepository> _allocations = new();
    private readonly AiTeamBuilderService _service;

    public AiTeamBuilderServiceTests()
    {
        _service = new AiTeamBuilderService(_employees.Object, _employeeSkills.Object, _allocations.Object);
    }

    [Fact]
    public async Task BuildAsync_RejectsEmptyRoleList()
    {
        var result = await _service.BuildAsync(new TeamBuilderRequest(Array.Empty<TeamBuilderRoleInput>(), null));
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task BuildAsync_RejectsBlankRoleTitle()
    {
        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task BuildAsync_RejectsMissingSkills()
    {
        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Dev", Array.Empty<RequiredSkillInput>(), 1),
        }, null);

        var result = await _service.BuildAsync(request);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task BuildAsync_ReportsNoSkillMatch_WhenNoOneHasRequiredSkill()
    {
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<EmployeeSkill>());
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Java Dev", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Filled.Should().BeEmpty();
        result.Value!.Unfilled.Should().HaveCount(1);
        result.Value!.Unfilled[0].Reason.Should().Be(GapReason.NO_SKILL_MATCH);
    }

    [Fact]
    public async Task BuildAsync_FillsRole_WhenBenchEmployeeMatches()
    {
        var employee = Fakes.Employee(1, 101);
        var javaSkill = new Skill { Id = 1, Name = "Java", Category = SkillCategory.Backend };
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[]
        {
            new EmployeeSkill { EmployeeId = 1, SkillId = 1, Skill = javaSkill, Proficiency = ProficiencyLevel.Advanced },
        });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Java Dev", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Filled.Should().HaveCount(1);
        result.Value.Filled[0].EmployeeId.Should().Be(1);
    }

    [Fact]
    public async Task BuildAsync_DoesNotAssignSamePersonTwice()
    {
        var employee = Fakes.Employee(1, 101);
        var javaSkill = new Skill { Id = 1, Name = "Java", Category = SkillCategory.Backend };
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[]
        {
            new EmployeeSkill { EmployeeId = 1, SkillId = 1, Skill = javaSkill, Proficiency = ProficiencyLevel.Advanced },
        });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Java Dev 1", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
            new TeamBuilderRoleInput("Java Dev 2", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Filled.Should().HaveCount(1);
        result.Value.Unfilled.Should().HaveCount(1);
        result.Value.Unfilled[0].Reason.Should().Be(GapReason.ALL_QUALIFIED_BUSY);
    }

    [Fact]
    public async Task BuildAsync_ReportsAllQualifiedBusy_WithEarliestAvailableDate()
    {
        var employee = Fakes.Employee(1, 101);
        var javaSkill = new Skill { Id = 1, Name = "Java", Category = SkillCategory.Backend };
        var futureFree = DateTime.UtcNow.Date.AddDays(30);
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[]
        {
            new EmployeeSkill { EmployeeId = 1, SkillId = 1, Skill = javaSkill, Proficiency = ProficiencyLevel.Advanced },
        });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                Fakes.Allocation(1, 1, 7, 100, DateTime.UtcNow.Date.AddDays(-5), futureFree),
            });

        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Java Dev", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Intermediate) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Unfilled.Should().HaveCount(1);
        result.Value.Unfilled[0].Reason.Should().Be(GapReason.ALL_QUALIFIED_BUSY);
        result.Value.Unfilled[0].SoonestAvailableFromDate.Should().Be(futureFree.AddDays(1));
    }

    [Fact]
    public async Task BuildAsync_RejectsProficiencyBelowMin()
    {
        var employee = Fakes.Employee(1, 101);
        var javaSkill = new Skill { Id = 1, Name = "Java", Category = SkillCategory.Backend };
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { employee });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[]
        {
            new EmployeeSkill { EmployeeId = 1, SkillId = 1, Skill = javaSkill, Proficiency = ProficiencyLevel.Beginner },
        });
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Allocation>());

        var request = new TeamBuilderRequest(new[]
        {
            new TeamBuilderRoleInput("Senior Java Dev", new[] { new RequiredSkillInput("Java", ProficiencyLevel.Advanced) }, 1),
        }, null);

        var result = await _service.BuildAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Unfilled.Should().HaveCount(1);
        result.Value.Unfilled[0].Reason.Should().Be(GapReason.NO_SKILL_MATCH);
    }
}
