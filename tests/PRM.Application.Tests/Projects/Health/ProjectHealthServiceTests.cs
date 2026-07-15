using FluentAssertions;
using Moq;
using PRM.Application.Abstractions.Persistence;
using PRM.Application.Email;
using PRM.Application.Projects.Health;
using PRM.Application.Tests.TestData;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using Xunit;

namespace PRM.Application.Tests.Projects.Health;

public class ProjectHealthServiceTests
{
    private readonly Mock<IProjectRepository> _projects = new();
    private readonly Mock<ISystemConfigRepository> _systemConfig = new();
    private readonly Mock<IAtRiskEmailNotifier> _notifier = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly ProjectHealthService _service;

    public ProjectHealthServiceTests()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.SystemConfig());
        _service = new ProjectHealthService(_projects.Object, _systemConfig.Object, _notifier.Object, _uow.Object);
    }

    [Fact]
    public async Task RecomputeAsync_ReturnsFailure_WhenProjectMissing()
    {
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Project?)null);

        var result = await _service.RecomputeAsync(1);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RecomputeAsync_ReturnsFailure_WhenConfigMissing()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.SystemConfiguration?)null);
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Fakes.Project(1, 10));

        var result = await _service.RecomputeAsync(1);
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RecomputeAsync_NoSave_WhenHealthUnchanged()
    {
        var project = Fakes.Project(1, 10, status: ProjectStatus.PLANNED, health: ProjectHealth.ON_TRACK);
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var result = await _service.RecomputeAsync(1);
        result.IsSuccess.Should().BeTrue();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RecomputeAsync_Persists_WhenHealthChanged()
    {
        var project = Fakes.Project(1, 10,
            startDate: DateTime.UtcNow.AddDays(-50), endDate: DateTime.UtcNow.AddDays(50),
            totalStoryPoints: 100,
            health: ProjectHealth.ON_TRACK,
            milestones: new[] { Fakes.Milestone(1, 1, MilestoneStatus.DONE, storyPoints: 10) });
        _projects.Setup(p => p.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(project);

        var result = await _service.RecomputeAsync(1);

        result.IsSuccess.Should().BeTrue();
        project.Health.Should().Be(ProjectHealth.AT_RISK);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RecomputeAllAsync_ReturnsChangedCount()
    {
        var untouched = Fakes.Project(1, 10, status: ProjectStatus.PLANNED, health: ProjectHealth.ON_TRACK);
        var flipped = Fakes.Project(2, 10,
            startDate: DateTime.UtcNow.AddDays(-50), endDate: DateTime.UtcNow.AddDays(50),
            totalStoryPoints: 100,
            health: ProjectHealth.ON_TRACK,
            milestones: new[] { Fakes.Milestone(1, 2, MilestoneStatus.DONE, storyPoints: 10) });

        _projects.Setup(p => p.ListAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { untouched, flipped });

        var result = await _service.RecomputeAllAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1);
        flipped.Health.Should().Be(ProjectHealth.AT_RISK);
    }

    [Fact]
    public async Task RecomputeAllAsync_ReturnsFailure_WhenConfigMissing()
    {
        _systemConfig.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((Domain.Entities.SystemConfiguration?)null);

        var result = await _service.RecomputeAllAsync();
        result.IsSuccess.Should().BeFalse();
    }
}
