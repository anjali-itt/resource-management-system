using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Ai;
using PRM.Application.Tests.TestData;
using PRM.Domain.Entities;
using Xunit;

namespace PRM.Application.Tests.Ai;

public class AiRiskSummaryServiceTests
{
    private readonly Mock<IProjectRepository> _projects = new();
    private readonly Mock<ITimesheetRepository> _timesheets = new();

    private AiRiskSummaryService BuildService(ILlmClient llm)
    {
        _timesheets.Setup(t => t.GetProjectStatsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProjectTimesheetStats(TotalHoursLogged: 40, EntryCount: 5, MissedTimesheetCount: 0));
        var factory = new FakeLlmClientFactory(llm);
        return new AiRiskSummaryService(_projects.Object, _timesheets.Object, factory);
    }

    [Fact]
    public async Task GenerateAsync_ReturnsFailure_WhenProjectMissing()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var result = await service.GenerateAsync(projectId: 1, requestingUserId: 10, isAdmin: false);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task GenerateAsync_ReturnsFailure_WhenManagerNotOwner()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, managerUserId: 999));

        var result = await service.GenerateAsync(projectId: 1, requestingUserId: 10, isAdmin: false);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task GenerateAsync_AllowsAdmin_ForAnyProject()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, managerUserId: 999));

        var result = await service.GenerateAsync(projectId: 1, requestingUserId: 10, isAdmin: true);
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateAsync_UsesLlmSummary_WhenAvailable()
    {
        var service = BuildService(FakeLlmClient.Succeeds("Everything is great."));
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, managerUserId: 10));

        var result = await service.GenerateAsync(1, 10, false);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Summary.Should().Be("Everything is great.");
        result.Value!.IsFallback.Should().BeFalse();
    }

    [Fact]
    public async Task GenerateAsync_FallsBack_WhenLlmDisabled()
    {
        var service = BuildService(FakeLlmClient.Disabled());
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, managerUserId: 10));

        var result = await service.GenerateAsync(1, 10, false);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsFallback.Should().BeTrue();
        result.Value!.Summary.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GenerateAsync_FallsBack_WhenLlmFails()
    {
        var service = BuildService(FakeLlmClient.Fails());
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, managerUserId: 10));

        var result = await service.GenerateAsync(1, 10, false);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsFallback.Should().BeTrue();
    }
}
