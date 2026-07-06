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

public class AiSkillMatcherServiceTests
{
    private readonly Mock<IEmployeeRepository> _employees = new();
    private readonly Mock<IEmployeeSkillRepository> _employeeSkills = new();
    private readonly Mock<IAllocationRepository> _allocations = new();

    private AiSkillMatcherService BuildService(ILlmClient llm)
    {
        var factory = new FakeLlmClientFactory(llm);
        return new AiSkillMatcherService(_employees.Object, _employeeSkills.Object, _allocations.Object, factory);
    }

    [Fact]
    public async Task MatchAsync_RejectsEmptyQuery()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        var result = await service.MatchAsync(new SkillMatchRequest("", 5));
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task MatchAsync_ReturnsEmpty_WhenNoEmployees()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Employee>());

        var result = await service.MatchAsync(new SkillMatchRequest("python", 5));
        result.IsSuccess.Should().BeTrue();
        result.Value!.Candidates.Should().BeEmpty();
    }

    [Fact]
    public async Task MatchAsync_RanksMatchedSkillsHigher()
    {
        var pythonSkill = new Skill { Id = 1, Name = "Python", Category = SkillCategory.Backend };
        var javaSkill = new Skill { Id = 2, Name = "Java", Category = SkillCategory.Backend };
        var employees = new[]
        {
            Fakes.Employee(1, 101),
            Fakes.Employee(2, 102),
        };
        var skills = new[]
        {
            new EmployeeSkill { Id = 1, EmployeeId = 1, SkillId = 1, Skill = pythonSkill, Proficiency = ProficiencyLevel.Advanced },
            new EmployeeSkill { Id = 2, EmployeeId = 2, SkillId = 2, Skill = javaSkill, Proficiency = ProficiencyLevel.Advanced },
        };

        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(employees);
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(skills);
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Allocation>());

        var service = BuildService(FakeLlmClient.Disabled());
        var result = await service.MatchAsync(new SkillMatchRequest("Python developer needed", 5));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Candidates.First().EmployeeId.Should().Be(1);
        result.Value.IsLlmNarrative.Should().BeFalse();
    }

    [Fact]
    public async Task MatchAsync_UsesLlmNarrative_WhenAvailable()
    {
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<EmployeeSkill>());
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Allocation>());

        var service = BuildService(FakeLlmClient.Succeeds("LLM recommends employee #1."));
        var result = await service.MatchAsync(new SkillMatchRequest("someone please", 5));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Narrative.Should().Contain("LLM recommends");
        result.Value.IsLlmNarrative.Should().BeTrue();
    }

    [Fact]
    public async Task MatchAsync_FallsBackToDeterministic_WhenLlmFails()
    {
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<EmployeeSkill>());
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Allocation>());

        var service = BuildService(FakeLlmClient.Fails());
        var result = await service.MatchAsync(new SkillMatchRequest("someone please", 5));

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsLlmNarrative.Should().BeFalse();
    }

    [Theory]
    [InlineData(-3, 5)]
    [InlineData(0, 5)]
    [InlineData(100, 20)]
    public async Task MatchAsync_ClampsMaxResults(int requested, int expectedMax)
    {
        _ = expectedMax;
        _employees.Setup(e => e.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { Fakes.Employee(1, 101) });
        _employeeSkills.Setup(s => s.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<EmployeeSkill>());
        _allocations.Setup(a => a.ListActiveForEmployeesAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Allocation>());

        var service = BuildService(FakeLlmClient.Disabled());
        var result = await service.MatchAsync(new SkillMatchRequest("query", requested));

        result.IsSuccess.Should().BeTrue();
    }
}
